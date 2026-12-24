using GCTL.Data.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GCTL.Data.Persistence.Configurations;

internal sealed class AuditEventConfiguration : IEntityTypeConfiguration<AuditEvent>
{
    public void Configure(EntityTypeBuilder<AuditEvent> builder)
    {
        builder.ToTable("GCTL_AuditEvents");
        builder.HasKey(auditEvent => auditEvent.Id);
        builder.Property(auditEvent => auditEvent.ActorUserId).HasMaxLength(450);
        builder.Property(auditEvent => auditEvent.Action).HasMaxLength(64).IsRequired();
        builder.Property(auditEvent => auditEvent.Module).HasMaxLength(64).IsRequired();
        builder.Property(auditEvent => auditEvent.EntityName).HasMaxLength(128).IsRequired();
        builder.Property(auditEvent => auditEvent.EntityId).HasMaxLength(450);
        builder.Property(auditEvent => auditEvent.CorrelationId).HasMaxLength(128).IsRequired();
        builder.Property(auditEvent => auditEvent.IpAddress).HasMaxLength(45);
        builder.Property(auditEvent => auditEvent.ChangeMetadata).IsRequired();
        builder.HasIndex(auditEvent => auditEvent.TimestampUtc);
        builder.HasIndex(auditEvent => new
        {
            auditEvent.Module,
            auditEvent.Action,
            auditEvent.TimestampUtc
        });
        builder.HasIndex(auditEvent => new
        {
            auditEvent.ActorUserId,
            auditEvent.TimestampUtc
        });
    }
}
