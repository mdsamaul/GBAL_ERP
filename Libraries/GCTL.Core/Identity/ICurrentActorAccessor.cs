namespace GCTL.Core.Identity;

public interface ICurrentActorAccessor
{
    string? UserId { get; }
    string? IpAddress { get; }
    string CorrelationId { get; }
}
