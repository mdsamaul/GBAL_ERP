namespace GCTL.Core.Auditing;

public sealed record AuditSearchQuery(
    string? ActorUserId = null,
    string? Action = null,
    string? Module = null,
    string? EntityName = null,
    string? EntityId = null,
    DateTimeOffset? FromUtc = null,
    DateTimeOffset? ToUtc = null);
