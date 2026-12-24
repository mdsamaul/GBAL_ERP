namespace GCTL.Core.Metadata;

public abstract class Entity : IAuditableEntity
{
    protected Entity(Guid id, DateTimeOffset createdAtUtc, string? createdBy = null)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Entity ID cannot be empty.", nameof(id));
        }

        EnsureUtc(createdAtUtc, nameof(createdAtUtc));

        Id = id;
        CreatedAtUtc = createdAtUtc;
        CreatedBy = NormalizeActor(createdBy);
    }

    public Guid Id { get; }
    public DateTimeOffset CreatedAtUtc { get; }
    public DateTimeOffset? UpdatedAtUtc { get; private set; }
    public string? CreatedBy { get; }
    public string? UpdatedBy { get; private set; }

    public void RecordUpdate(DateTimeOffset updatedAtUtc, string? updatedBy = null)
    {
        EnsureUtc(updatedAtUtc, nameof(updatedAtUtc));
        if (updatedAtUtc < CreatedAtUtc)
        {
            throw new ArgumentOutOfRangeException(
                nameof(updatedAtUtc),
                "Update time cannot be earlier than creation time.");
        }

        UpdatedAtUtc = updatedAtUtc;
        UpdatedBy = NormalizeActor(updatedBy);
    }

    private static void EnsureUtc(DateTimeOffset timestamp, string parameterName)
    {
        if (timestamp.Offset != TimeSpan.Zero)
        {
            throw new ArgumentException("Audit timestamps must use UTC.", parameterName);
        }
    }

    private static string? NormalizeActor(string? actor) =>
        string.IsNullOrWhiteSpace(actor) ? null : actor.Trim();
}
