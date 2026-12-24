namespace GCTL.Core.Auditing;

public sealed record AuditEventSummary(
    Guid Id,
    string? ActorUserId,
    string Action,
    string Module,
    string EntityName,
    string? EntityId,
    DateTimeOffset TimestampUtc,
    string CorrelationId,
    string? IpAddress,
    string ChangeMetadata);
