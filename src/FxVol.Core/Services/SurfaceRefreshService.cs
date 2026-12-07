using FxVol.Core.Abstractions;
using FxVol.Core.Domain;
using FxVol.Core.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FxVol.Core.Services;

public interface ISurfaceRefreshService
{
    Task<RefreshResult> RefreshAllAsync(CancellationToken cancellationToken);
}

public sealed record RefreshResult(IReadOnlyList<string> Pairs, DateTime CompletedAt);

public sealed class SurfaceRefreshService(
    IMarketDataClient client,
    IVolSurfaceStore store,
    IOptions<MarketDataOptions> options,
    ILogger<SurfaceRefreshService> logger) : ISurfaceRefreshService
{
    public async Task<RefreshResult> RefreshAllAsync(CancellationToken cancellationToken)
    {
        var pairs = options.Value.Pairs;
        var surfaces = new List<VolSurface>(pairs.Count);
        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = options.Value.MaxRefreshParallelism,
            CancellationToken = cancellationToken
        };

        Parallel.ForEach(pairs, parallelOptions, pair =>
        {
            var snapshot = client.GetSnapshotAsync(pair, cancellationToken).Result;
            if (snapshot is null)
            {
                return;
            }

            var errors = QuoteValidator.Validate(snapshot.Quotes);
            if (errors.Count > 0)
            {
                logger.LogWarning("Rejected upstream snapshot for {Pair}: {Errors}", pair, string.Join("; ", errors));
                return;
            }

            surfaces.Add(snapshot.ToSurface());
        });

        foreach (var surface in surfaces)
        {
            await store.SaveAsync(surface, cancellationToken);
        }

        logger.LogInformation("Refreshed {Count} surfaces from upstream", surfaces.Count);
        return new RefreshResult(surfaces.Select(s => s.Pair).Order().ToList(), DateTime.UtcNow);
    }
}
