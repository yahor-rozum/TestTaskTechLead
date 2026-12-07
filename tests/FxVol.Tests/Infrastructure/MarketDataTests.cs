using FxVol.Core.Options;
using FxVol.Core.Services;
using FxVol.Infrastructure.Fakes;
using FxVol.Infrastructure.Upstream;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace FxVol.Tests.Infrastructure;

public class MarketDataTests
{
    private static MarketDataClient CreateClient() => new(
        Options.Create(new UpstreamOptions { BaseUrl = "https://upstream.test/api/v2/", ApiKey = "test" }),
        () => new FakeMarketDataHandler(),
        NullLogger<MarketDataClient>.Instance);

    [Fact]
    public async Task GetSnapshotAsync_ReturnsQuotesForEveryTenorAndStrike()
    {
        var snapshot = await CreateClient().GetSnapshotAsync("EURUSD");

        Assert.NotNull(snapshot);
        Assert.Equal("EURUSD", snapshot.Pair);
        Assert.Equal(FakeMarketData.Tenors.Length * 5, snapshot.Quotes.Count);
        Assert.Equal(DateTimeKind.Utc, snapshot.AsOf.Kind);
    }

    [Fact]
    public async Task ToSurface_StoresVolsAsDecimals()
    {
        var snapshot = await CreateClient().GetSnapshotAsync("EURUSD");

        var surface = snapshot!.ToSurface();

        var point = surface.Smile("1M").Single(p => p.Strike == 1.08);
        Assert.Equal(0.072, point.Vol, 10);
    }

    [Fact]
    public async Task RefreshAllAsync_LoadsEveryConfiguredPair()
    {
        var store = new InMemoryVolSurfaceStore();
        var options = Options.Create(new MarketDataOptions { Pairs = ["EURUSD", "USDJPY", "EURGBP", "GBPUSD"] });
        var refresh = new SurfaceRefreshService(CreateClient(), store, options, NullLogger<SurfaceRefreshService>.Instance);

        var result = await refresh.RefreshAllAsync(CancellationToken.None);

        Assert.Equal(["EURGBP", "EURUSD", "GBPUSD", "USDJPY"], result.Pairs);
        Assert.Equal(4, (await store.GetAllAsync()).Count);
    }
}
