namespace GoodBagsAndAccessories.Service.Time;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
