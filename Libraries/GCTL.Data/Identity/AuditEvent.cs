using GCTL.Core.Metadata;

namespace GCTL.Data.Identity;

public sealed class AuditEvent : IEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? ActorUserId { get; set; }
    public required string Action { get; set; }
    public required string Module { get; set; }
    public required string EntityName { get; set; }
    public string? EntityId { get; set; }
    public DateTimeOffset TimestampUtc { get; set; }
    public required string CorrelationId { get; set; }
    public string? IpAddress { get; set; }
    public required string ChangeMetadata { get; set; }
}
