using GCTL.Data.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GCTL.Data.Persistence.Configurations;

internal sealed class PermissionEntityConfiguration : IEntityTypeConfiguration<PermissionEntity>
{
    public void Configure(EntityTypeBuilder<PermissionEntity> builder)
    {
        builder.ToTable("GCTL_Permissions");
        builder.HasKey(permission => permission.Name);
        builder.Property(permission => permission.Name).HasMaxLength(128);
        builder.Property(permission => permission.Module).HasMaxLength(64).IsRequired();
        builder.Property(permission => permission.Action).HasMaxLength(64).IsRequired();
        builder.Property(permission => permission.Description).HasMaxLength(256).IsRequired();
        builder.Property(permission => permission.IsSystem).HasDefaultValue(true);
        builder.HasIndex(permission => new { permission.Module, permission.Action }).IsUnique();
    }
}
