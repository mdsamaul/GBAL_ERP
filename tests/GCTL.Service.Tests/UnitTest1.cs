using GCTL.Service;
using GCTL.Service.Time;
using Microsoft.Extensions.DependencyInjection;

namespace GCTL.Service.Tests;

public class ApplicationServiceTests
{
    [Fact]
    public void Registration_ProvidesUtcClock()
    {
        var services = new ServiceCollection().AddApplicationServices();
        using var provider = services.BuildServiceProvider();

        var clock = provider.GetRequiredService<IClock>();

        Assert.Equal(TimeSpan.Zero, clock.UtcNow.Offset);
    }
}
