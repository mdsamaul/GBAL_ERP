namespace GCTL.Core.Metadata;

public interface IAuditableEntity<TId>
{
    TId Id { get; }
    DateTimeOffset CreatedAtUtc { get; }
    DateTimeOffset? UpdatedAtUtc { get; }
    string? CreatedBy { get; }
    string? UpdatedBy { get; }
}
