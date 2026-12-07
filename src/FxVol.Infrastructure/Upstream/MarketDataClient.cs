using System.Net.Http.Json;
using System.Text.Json;
using FxVol.Core.Abstractions;
using FxVol.Core.Domain;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FxVol.Infrastructure.Upstream;

public sealed class MarketDataClient : IMarketDataClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly UpstreamOptions _options;
    private readonly Func<HttpMessageHandler> _createHandler;
    private readonly ILogger<MarketDataClient> _logger;

    public MarketDataClient(IOptions<UpstreamOptions> options, Func<HttpMessageHandler> createHandler, ILogger<MarketDataClient> logger)
    {
        _options = options.Value;
        _createHandler = createHandler;
        _logger = logger;
    }

    public async Task<MarketSnapshot?> GetSnapshotAsync(string pair, CancellationToken cancellationToken = default)
    {
        try
        {
            using var http = new HttpClient(_createHandler())
            {
                BaseAddress = new Uri(_options.BaseUrl),
                Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds)
            };
            http.DefaultRequestHeaders.Add("X-Api-Key", _options.ApiKey);

            using var response = await http.GetAsync($"surfaces/{Uri.EscapeDataString(pair)}", cancellationToken);
            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadFromJsonAsync<UpstreamSurfaceResponse>(JsonOptions, cancellationToken);
            if (body is null)
            {
                return null;
            }

            _logger.LogInformation("Fetched {QuoteCount} quotes for {Pair} as of {AsOf}", body.Quotes.Count, body.Pair, body.AsOf);
            return new MarketSnapshot(body.Pair, body.AsOf, body.Quotes);
        }
        catch (Exception)
        {
            return null;
        }
    }

    private sealed record UpstreamSurfaceResponse(string Pair, DateTime AsOf, List<MarketQuote> Quotes);
}
