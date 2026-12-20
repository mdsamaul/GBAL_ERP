using GCTL.Service.Time;
using Microsoft.Extensions.DependencyInjection;

namespace GCTL.Service;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<IClock, SystemClock>();
        return services;
    }
}
