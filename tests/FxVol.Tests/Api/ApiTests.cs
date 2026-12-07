using System.Net;
using System.Net.Http.Json;
using FxVol.Api.Contracts;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FxVol.Tests.Api;

public class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Health_IsHealthyOnceSurfacesAreLoaded()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ListPairs_ReturnsEverySupportedPair()
    {
        var pairs = await _client.GetFromJsonAsync<List<PairResponse>>("/api/pairs");

        Assert.NotNull(pairs);
        Assert.Equal(["EURUSD", "USDJPY", "EURGBP", "GBPUSD"], pairs.Select(p => p.Pair));
        Assert.All(pairs, p => Assert.True(p.Loaded));
    }

    [Fact]
    public async Task GetSurface_ReturnsAllTenors()
    {
        var surface = await _client.GetFromJsonAsync<SurfaceResponse>("/api/surfaces/eurusd");

        Assert.NotNull(surface);
        Assert.Equal("EURUSD", surface.Pair);
        Assert.Equal(8, surface.Tenors.Count);
    }

    [Fact]
    public async Task GetSurface_UnknownPair_Returns404()
    {
        var response = await _client.GetAsync("/api/surfaces/AUDNZD");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetVol_ReturnsVolInDecimalRange()
    {
        var vol = await _client.GetFromJsonAsync<VolResponse>("/api/surfaces/GBPUSD/vol?tenor=2M&strike=1.27");

        Assert.NotNull(vol);
        Assert.Equal("2M", vol.Tenor);
        Assert.InRange(vol.Vol, 0.001, 2.0);
    }

    [Fact]
    public async Task UploadQuotes_ValidQuotes_Returns200()
    {
        var request = new
        {
            quotes = new[]
            {
                new { tenor = "1M", strike = 0.85, vol = 5.1 },
                new { tenor = "3M", strike = 0.85, vol = 5.2 },
            }
        };

        var response = await _client.PostAsJsonAsync("/api/surfaces/EURGBP/quotes", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UploadQuotes_OutOfRangeVol_Returns400()
    {
        var request = new { quotes = new[] { new { tenor = "1M", strike = 1.08, vol = 350.0 } } };

        var response = await _client.PostAsJsonAsync("/api/surfaces/EURUSD/quotes", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UploadQuotes_UnsupportedPair_Returns404()
    {
        var request = new { quotes = new[] { new { tenor = "1M", strike = 0.65, vol = 9.1 } } };

        var response = await _client.PostAsJsonAsync("/api/surfaces/AUDUSD/quotes", request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_ReloadsEveryPair()
    {
        var response = await _client.PostAsync("/api/surfaces/refresh", null);

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<RefreshResponse>();
        Assert.Equal(4, body!.Refreshed.Count);
    }
}
