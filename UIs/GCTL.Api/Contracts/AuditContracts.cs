namespace GCTL.Api.Contracts;

/// <summary>Safe audit event details; change metadata contains field names only.</summary>
public sealed record AuditEventResponse(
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
