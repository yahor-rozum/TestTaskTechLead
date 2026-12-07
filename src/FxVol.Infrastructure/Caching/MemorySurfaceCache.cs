using System.Diagnostics.CodeAnalysis;
using FxVol.Core.Abstractions;
using FxVol.Core.Domain;
using FxVol.Core.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace FxVol.Infrastructure.Caching;

public sealed class MemorySurfaceCache(IMemoryCache cache, IOptions<MarketDataOptions> options) : ISurfaceCache
{
    public bool TryGet(string pair, [NotNullWhen(true)] out VolSurface? surface) =>
        cache.TryGetValue(pair, out surface) && surface is not null;

    public void Set(VolSurface surface) =>
        cache.Set(surface.Pair, surface, new MemoryCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromMinutes(options.Value.CacheSlidingExpirationMinutes)
        });

    public void Remove(string pair) => cache.Remove(pair);
}
