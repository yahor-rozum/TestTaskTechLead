using FxVol.Core.Domain;
using FxVol.Core.Options;
using FxVol.Core.Services;
using FxVol.Infrastructure.Caching;
using FxVol.Infrastructure.Fakes;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace FxVol.Tests.Core;

public class SurfaceServiceTests
{
    private readonly InMemoryVolSurfaceStore _store = new();
    private readonly SurfaceService _service;

    public SurfaceServiceTests()
    {
        var cache = new MemorySurfaceCache(new MemoryCache(new MemoryCacheOptions()), Options.Create(new MarketDataOptions()));
        _service = new SurfaceService(_store, cache, NullLogger<SurfaceService>.Instance);
    }

    [Fact]
    public async Task UploadAsync_StoresSurface()
    {
        var quotes = new[]
        {
            new MarketQuote("1M", 1.05, 7.4), new MarketQuote("1M", 1.10, 7.2),
            new MarketQuote("3M", 1.05, 7.2), new MarketQuote("3M", 1.10, 7.0),
        };

        var result = await _service.UploadAsync("EURUSD", quotes, CancellationToken.None);

        Assert.True(result.Succeeded);
        var stored = await _store.GetAsync("EURUSD");
        Assert.NotNull(stored);
        Assert.Equal(4, stored.Points.Count);
        Assert.Equal(["1M", "3M"], stored.Tenors);
    }

    [Fact]
    public async Task UploadAsync_InvalidQuotes_ReturnsErrorsAndStoresNothing()
    {
        var result = await _service.UploadAsync("EURUSD", [new MarketQuote("1M", 1.05, 900)], CancellationToken.None);

        Assert.False(result.Succeeded);
        Assert.NotEmpty(result.Errors);
        Assert.Null(await _store.GetAsync("EURUSD"));
    }

    [Fact]
    public async Task GetVolAsync_ReadsFromStoredSurface()
    {
        await _store.SaveAsync(new VolSurface("USDJPY", DateTime.UtcNow,
        [
            new VolPoint("1M", 150, 0.1035),
            new VolPoint("3M", 150, 0.1010),
        ]));

        var quote = await _service.GetVolAsync("USDJPY", "3M", 150, CancellationToken.None);

        Assert.Equal(0.1010, quote.Vol, 10);
        Assert.Equal("3M", quote.Tenor);
    }
}
