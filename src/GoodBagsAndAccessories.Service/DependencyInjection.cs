using GoodBagsAndAccessories.Service.Time;
using Microsoft.Extensions.DependencyInjection;

namespace GoodBagsAndAccessories.Service;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        return services;
    }
}
