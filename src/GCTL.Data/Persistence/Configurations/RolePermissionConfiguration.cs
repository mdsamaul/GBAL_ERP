using GCTL.Data.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GCTL.Data.Persistence.Configurations;

internal sealed class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.ToTable("GCTL_RolePermissions");
        builder.HasKey(permission => new { permission.RoleId, permission.PermissionName });
        builder.Property(permission => permission.RoleId).HasMaxLength(450);
        builder.Property(permission => permission.PermissionName).HasMaxLength(128);
        builder.HasOne<GCTLRole>()
            .WithMany()
            .HasForeignKey(permission => permission.RoleId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<PermissionEntity>()
            .WithMany()
            .HasForeignKey(permission => permission.PermissionName)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
