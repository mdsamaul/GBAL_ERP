using System.Text.Json;
using GCTL.Core.Identity;
using GCTL.Core.Metadata;
using GCTL.Data.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GCTL.Data.Persistence;

public sealed class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    ICurrentActorAccessor currentActor,
    TimeProvider timeProvider)
    : IdentityDbContext<GCTLUser, GCTLRole, string>(options)
{
    private static readonly HashSet<string> AuditedPropertyNames = new(StringComparer.Ordinal)
    {
        "AccessFailedCount",
        "EmailConfirmed",
        "IsActive",
        "IsProtected",
        "IsSystemRole",
        "LockoutEnabled",
        "PermissionName",
        "RoleId",
        "Status",
        "TwoFactorEnabled"
    };

    public DbSet<PermissionEntity> Permissions => Set<PermissionEntity>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        SeedSystemRoles(builder);
        SeedPermissions(builder);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        PrepareAuditEvents();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        PrepareAuditEvents();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void PrepareAuditEvents()
    {
        ChangeTracker.DetectChanges();

        if (ChangeTracker.Entries<AuditEvent>().Any(entry =>
                entry.State is EntityState.Modified or EntityState.Deleted))
        {
            throw new InvalidOperationException("Audit events are append-only.");
        }

        var timestamp = timeProvider.GetUtcNow();
        var auditEvents = new List<AuditEvent>();

        foreach (var entry in ChangeTracker.Entries().Where(IsAuditableEntry).ToArray())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified or EntityState.Deleted))
            {
                continue;
            }

            UpdateAuditMetadata(entry, timestamp);

            var changedProperties = entry.Properties
                .Where(property => property.IsModified || entry.State == EntityState.Added)
                .Select(property => property.Metadata.Name)
                .Where(AuditedPropertyNames.Contains)
                .Distinct(StringComparer.Ordinal)
                .Order(StringComparer.Ordinal)
                .ToArray();

            auditEvents.Add(new AuditEvent
            {
                ActorUserId = currentActor.UserId,
                Action = ResolveAction(entry),
                Module = ResolveModule(entry.Entity),
                EntityName = ResolveEntityName(entry.Entity),
                EntityId = ResolveEntityId(entry),
                TimestampUtc = timestamp,
                CorrelationId = currentActor.CorrelationId,
                IpAddress = currentActor.IpAddress,
                ChangeMetadata = JsonSerializer.Serialize(changedProperties)
            });
        }

        AuditEvents.AddRange(auditEvents);
    }

    private static bool IsAuditableEntry(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry) =>
        entry.Entity is GCTLUser or GCTLRole or RolePermission or IdentityUserRole<string>;

    private void UpdateAuditMetadata(
        Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry,
        DateTimeOffset timestamp)
    {
        if (entry.State == EntityState.Added)
        {
            if (entry.Entity is GCTLUser user)
            {
                user.CreatedAtUtc = timestamp;
                user.CreatedBy = currentActor.UserId;
            }
            else if (entry.Entity is GCTLRole role)
            {
                role.CreatedAtUtc = timestamp;
                role.CreatedBy = currentActor.UserId;
            }

            return;
        }

        if (entry.State != EntityState.Modified)
        {
            return;
        }

        if (entry.Entity is GCTLUser updatedUser)
        {
            updatedUser.UpdatedAtUtc = timestamp;
            updatedUser.UpdatedBy = currentActor.UserId;
        }
        else if (entry.Entity is GCTLRole updatedRole)
        {
            updatedRole.UpdatedAtUtc = timestamp;
            updatedRole.UpdatedBy = currentActor.UserId;
        }
    }

    private static string ResolveAction(
        Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
    {
        if (entry.Entity is IdentityUserRole<string>)
        {
            return entry.State == EntityState.Added ? "RoleAssigned" : "RoleRemoved";
        }

        if (entry.Entity is GCTLUser &&
            entry.State == EntityState.Modified &&
            entry.Property(nameof(GCTLUser.PasswordHash)).IsModified)
        {
            return "PasswordChanged";
        }

        return entry.State switch
        {
            EntityState.Added => "Create",
            EntityState.Modified => "Update",
            EntityState.Deleted => "Delete",
            _ => "Unknown"
        };
    }

    private static string ResolveModule(object entity) =>
        entity is GCTLRole or RolePermission ? "Role" : "User";

    private static string ResolveEntityName(object entity) =>
        entity switch
        {
            GCTLUser => nameof(GCTLUser),
            GCTLRole => nameof(GCTLRole),
            RolePermission => nameof(RolePermission),
            IdentityUserRole<string> => "UserRole",
            _ => throw new InvalidOperationException("Unsupported auditable entity.")
        };

    private static string? ResolveEntityId(
        Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry) =>
        entry.Entity switch
        {
            GCTLUser user => user.Id,
            GCTLRole role => role.Id,
            RolePermission permission => $"{permission.RoleId}:{permission.PermissionName}",
            IdentityUserRole<string> userRole => userRole.UserId,
            _ => null
        };

    private static void SeedSystemRoles(ModelBuilder builder) =>
        builder.Entity<GCTLRole>().HasData(SystemRoleCatalog.Roles);

    private static void SeedPermissions(ModelBuilder builder)
    {
        var permissions = new BuiltInPermissionDefinitionProvider()
            .GetPermissions()
            .Select(permission => new PermissionEntity
            {
                Name = permission.Name,
                Module = permission.Module,
                Action = permission.Action,
                Description = permission.Description,
                IsSystem = true
            })
            .ToArray();

        builder.Entity<PermissionEntity>().HasData(permissions);
        builder.Entity<RolePermission>().HasData(
            permissions.Select(permission => new RolePermission
            {
                RoleId = SystemRoleCatalog.SuperAdminId,
                PermissionName = permission.Name
            }).ToArray());
    }
}
