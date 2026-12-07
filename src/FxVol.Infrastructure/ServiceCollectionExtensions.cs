using FxVol.Core.Abstractions;
using FxVol.Infrastructure.Caching;
using FxVol.Infrastructure.Fakes;
using FxVol.Infrastructure.Upstream;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FxVol.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddSingleton<ISurfaceCache, MemorySurfaceCache>();

        // No database yet: surfaces live in memory for the lifetime of the process.
        services.AddSingleton<IVolSurfaceStore, InMemoryVolSurfaceStore>();

        services.AddSingleton<Func<HttpMessageHandler>>(sp =>
        {
            var upstream = sp.GetRequiredService<IOptions<UpstreamOptions>>().Value;
            return upstream.UseFakeHandler
                ? () => new FakeMarketDataHandler()
                : () => new HttpClientHandler();
        });
        services.AddSingleton<IMarketDataClient, MarketDataClient>();

        return services;
    }
}
