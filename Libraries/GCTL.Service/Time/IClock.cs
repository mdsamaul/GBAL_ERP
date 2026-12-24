namespace GCTL.Service.Time;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
