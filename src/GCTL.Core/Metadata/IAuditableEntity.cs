namespace GCTL.Core.Metadata;

public interface IAuditableEntity : IEntity
{
    DateTimeOffset CreatedAtUtc { get; }
    DateTimeOffset? UpdatedAtUtc { get; }
    string? CreatedBy { get; }
    string? UpdatedBy { get; }
}
