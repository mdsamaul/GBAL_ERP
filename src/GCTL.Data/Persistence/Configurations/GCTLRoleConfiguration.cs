using GCTL.Data.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GCTL.Data.Persistence.Configurations;

internal sealed class GCTLRoleConfiguration : IEntityTypeConfiguration<GCTLRole>
{
    public void Configure(EntityTypeBuilder<GCTLRole> builder)
    {
        builder.Property(role => role.IsSystemRole).HasDefaultValue(false);
        builder.Property(role => role.IsProtected).HasDefaultValue(false);
        builder.Property(role => role.IsActive).HasDefaultValue(true);
        builder.Property(role => role.CreatedBy).HasMaxLength(450);
        builder.Property(role => role.UpdatedBy).HasMaxLength(450);
    }
}
