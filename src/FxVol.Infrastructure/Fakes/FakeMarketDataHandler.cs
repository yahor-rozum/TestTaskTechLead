// Test scaffolding: stands in for the upstream market data API in local runs and tests. Leave as is.
using System.Net;
using System.Net.Http.Json;

namespace FxVol.Infrastructure.Fakes;

/// <summary>Answers <c>GET surfaces/{pair}</c> with seed data in the upstream API's JSON format (vols in percent).</summary>
public sealed class FakeMarketDataHandler : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var segments = request.RequestUri?.AbsolutePath.Trim('/').Split('/') ?? [];
        if (request.Method != HttpMethod.Get || segments.Length < 2 || segments[^2] != "surfaces")
        {
            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }

        var pair = Uri.UnescapeDataString(segments[^1]);
        await Task.Delay(FakeMarketData.LatencyFor(pair), cancellationToken);

        if (!FakeMarketData.TryCreateResponse(pair, DateTime.UtcNow, out var body))
        {
            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }

        return new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(body) };
    }
}
