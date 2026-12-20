using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using GCTL.Core.Identity;
using GCTL.Data.Identity;
using GCTL.Data.Persistence;
using GCTL.Service;
using GCTL.Service.Auditing;
using GCTL.Service.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GCTL.IntegrationTests;

public sealed class IdentitySecurityTests
{
    [Fact]
    public async Task UserCreation_UsesIdentityPasswordHasher_AndDoesNotAuditSecrets()
    {
        using var provider = CreateProvider();
        using var scope = provider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.EnsureCreatedAsync();

        var users = scope.ServiceProvider.GetRequiredService<IUserManagementService>();
        var result = await users.CreateUserAsync(
            new NewIdentityUser(
                "test.user",
                "test.user@example.test",
                "Test User",
                null,
                null,
                "StrongPassword!42"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var user = await scope.ServiceProvider.GetRequiredService<UserManager<GCTLUser>>()
            .FindByNameAsync("test.user");
        Assert.NotNull(user);
        Assert.Equal(UserAccountStatus.PendingActivation, user.Status);
        Assert.False(user.EmailConfirmed);
        Assert.NotEqual("StrongPassword!42", user.PasswordHash);
        Assert.True(await scope.ServiceProvider.GetRequiredService<UserManager<GCTLUser>>()
            .CheckPasswordAsync(user, "StrongPassword!42"));
        var statistics = await users.GetUserStatisticsAsync(CancellationToken.None);
        Assert.Equal(new IdentityUserStatistics(1, 0, 0, 1), statistics);

        var audit = await dbContext.AuditEvents.SingleAsync();
        var auditDetails = await scope.ServiceProvider
            .GetRequiredService<IAuditQueryService>()
            .GetByIdAsync(audit.Id, CancellationToken.None);
        Assert.NotNull(auditDetails);
        Assert.Equal(audit.Id, auditDetails.Id);
        Assert.DoesNotContain("StrongPassword!42", audit.ChangeMetadata, StringComparison.Ordinal);
        Assert.DoesNotContain("PasswordHash", audit.ChangeMetadata, StringComparison.Ordinal);
        Assert.DoesNotContain("SecurityStamp", audit.ChangeMetadata, StringComparison.Ordinal);
        Assert.DoesNotContain("test.user@example.test", audit.ChangeMetadata, StringComparison.Ordinal);

        audit.Action = "Tampered";
        await Assert.ThrowsAsync<InvalidOperationException>(() => dbContext.SaveChangesAsync());
    }

    [Fact]
    public async Task Authentication_RejectsInvalidLockedAndInactiveUsers()
    {
        using var provider = CreateProvider();
        using var scope = provider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.EnsureCreatedAsync();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<GCTLUser>>();
        var inactiveUser = NewUser("inactive.user", UserAccountStatus.Inactive);
        Assert.True((await userManager.CreateAsync(inactiveUser, "StrongPassword!42")).Succeeded);

        var lockedUser = NewUser("locked.user", UserAccountStatus.Active);
        Assert.True((await userManager.CreateAsync(lockedUser, "StrongPassword!42")).Succeeded);

        var authentication = scope.ServiceProvider.GetRequiredService<GCTL.Service.Identity.IAuthenticationService>();
        var inactive = await authentication.SignInAsync(
            inactiveUser.UserName!,
            "StrongPassword!42",
            false,
            CancellationToken.None);
        Assert.Equal(IdentityLoginStatus.Inactive, inactive.Status);

        var invalid = await authentication.SignInAsync(
            lockedUser.UserName!,
            "WrongPassword!42",
            false,
            CancellationToken.None);
        Assert.Equal(IdentityLoginStatus.InvalidCredentials, invalid.Status);

        IdentityLoginOutcome? finalAttempt = null;
        for (var attempt = 0; attempt < 6; attempt++)
        {
            finalAttempt = await authentication.SignInAsync(
                lockedUser.UserName!,
                "WrongPassword!42",
                false,
                CancellationToken.None);
        }

        Assert.Equal(IdentityLoginStatus.LockedOut, finalAttempt?.Status);
    }

    [Fact]
    public async Task UserCanReceiveMultipleRoles_AndOnlyExplicitPermissionsAuthorize()
    {
        using var provider = CreateProvider();
        using var scope = provider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.EnsureCreatedAsync();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<GCTLUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<GCTLRole>>();
        var user = NewUser("roles.user", UserAccountStatus.Active);
        Assert.True((await userManager.CreateAsync(user, "StrongPassword!42")).Succeeded);
        var roleOne = new GCTLRole { Name = "Warehouse" };
        var roleTwo = new GCTLRole { Name = "Planner" };
        Assert.True((await roleManager.CreateAsync(roleOne)).Succeeded);
        Assert.True((await roleManager.CreateAsync(roleTwo)).Succeeded);

        var userManagement = scope.ServiceProvider.GetRequiredService<IUserManagementService>();
        Assert.True((await userManagement.AssignRoleAsync(
            "another-operator",
            user.Id,
            roleOne.Id,
            CancellationToken.None)).IsSuccess);
        Assert.True((await userManagement.AssignRoleAsync(
            "another-operator",
            user.Id,
            roleTwo.Id,
            CancellationToken.None)).IsSuccess);

        var assignedRoles = await userManager.GetRolesAsync(user);
        Assert.Contains("Warehouse", assignedRoles);
        Assert.Contains("Planner", assignedRoles);

        var selfAssignment = await userManagement.AssignRoleAsync(
            user.Id,
            user.Id,
            roleOne.Id,
            CancellationToken.None);
        Assert.Equal("User.SelfRoleChange", selfAssignment.Error?.Code);

        var permissionResolver = scope.ServiceProvider.GetRequiredService<IPermissionResolver>();
        Assert.False(await permissionResolver.HasPermissionAsync(
            user.Id,
            "User.View",
            CancellationToken.None));
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, user.Id)],
            authenticationType: "integration"));
        var authorization = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();
        Assert.False((await authorization.AuthorizeAsync(
            principal,
            PermissionPolicyProvider.For("User.View"))).Succeeded);

        var superAdmin = await roleManager.FindByNameAsync(IdentitySystemRoles.SuperAdmin);
        Assert.NotNull(superAdmin);
        Assert.True((await userManager.AddToRoleAsync(user, superAdmin.Name!)).Succeeded);
        Assert.True(await permissionResolver.HasPermissionAsync(
            user.Id,
            "User.View",
            CancellationToken.None));

        Assert.True((await authorization.AuthorizeAsync(
            principal,
            PermissionPolicyProvider.For("User.View"))).Succeeded);

        var selfPermissionChange = await scope.ServiceProvider
            .GetRequiredService<IRoleManagementService>()
            .AssignPermissionAsync(
                user.Id,
                superAdmin.Id,
                "User.View",
                CancellationToken.None);
        Assert.Equal("Role.SelfPrivilegeChange", selfPermissionChange.Error?.Code);
    }

    [Fact]
    public async Task LastActiveSuperAdmin_CannotBeDeactivatedOrRemoved()
    {
        using var provider = CreateProvider();
        using var scope = provider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.EnsureCreatedAsync();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<GCTLUser>>();
        var user = NewUser("super.admin", UserAccountStatus.Active);
        Assert.True((await userManager.CreateAsync(user, "StrongPassword!42")).Succeeded);
        Assert.True((await userManager.AddToRoleAsync(user, IdentitySystemRoles.SuperAdmin)).Succeeded);

        var userManagement = scope.ServiceProvider.GetRequiredService<IUserManagementService>();
        var deactivate = await userManagement.SetUserStatusAsync(
            "another-operator",
            user.Id,
            UserAccountStatus.Inactive,
            CancellationToken.None);
        Assert.True(deactivate.IsFailure);
        Assert.Equal("User.LastSuperAdmin", deactivate.Error?.Code);

        var superAdminRole = await scope.ServiceProvider.GetRequiredService<RoleManager<GCTLRole>>()
            .FindByNameAsync(IdentitySystemRoles.SuperAdmin);
        Assert.NotNull(superAdminRole);
        var remove = await userManagement.RemoveRoleAsync(
            "another-operator",
            user.Id,
            superAdminRole.Id,
            CancellationToken.None);
        Assert.True(remove.IsFailure);
        Assert.Equal("User.LastSuperAdmin", remove.Error?.Code);
    }

    private static GCTLUser NewUser(string userName, UserAccountStatus status) =>
        new()
        {
            UserName = userName,
            Email = $"{userName}@example.test",
            DisplayName = userName,
            Status = status,
            EmailConfirmed = true
        };

    private static ServiceProvider CreateProvider()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection();
        services
            .AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies();
        services.AddApplicationServices();
        services.AddAuthorization();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Server=(local);Database=GctlIdentityTests"
            })
            .Build();
        services.AddData(configuration);
        services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
        services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
        services.RemoveAll<ApplicationDbContext>();
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        return services.BuildServiceProvider();
    }
}
