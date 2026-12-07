using FxVol.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FxVol.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddSingleton<IVolInterpolator, VolInterpolator>();
        services.AddSingleton<ISurfaceService, SurfaceService>();
        services.AddSingleton<ISurfaceRefreshService, SurfaceRefreshService>();
        return services;
    }
}
