using GCTL.Data.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GCTL.Data.Persistence.Configurations;

internal sealed class GCTLUserConfiguration : IEntityTypeConfiguration<GCTLUser>
{
    public void Configure(EntityTypeBuilder<GCTLUser> builder)
    {
        builder.Property(user => user.Department).HasMaxLength(100);
        builder.Property(user => user.JobTitle).HasMaxLength(100);
        builder.Property(user => user.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .HasDefaultValue(GCTL.Core.Identity.UserAccountStatus.PendingActivation);
        builder.Property(user => user.CreatedBy).HasMaxLength(450);
        builder.Property(user => user.UpdatedBy).HasMaxLength(450);
    }
}
