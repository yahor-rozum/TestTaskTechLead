using FxVol.Core.Abstractions;
using FxVol.Core.Options;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace FxVol.Api.Health;

/// <summary>Healthy once every supported pair has a surface loaded.</summary>
public sealed class SurfacesLoadedHealthCheck(IVolSurfaceStore store, IOptions<MarketDataOptions> options) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var loaded = (await store.GetAllAsync(cancellationToken))
            .Select(s => s.Pair)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var missing = options.Value.Pairs.Where(p => !loaded.Contains(p)).ToList();
        return missing.Count == 0
            ? HealthCheckResult.Healthy($"{loaded.Count} surfaces loaded.")
            : HealthCheckResult.Degraded($"No surface loaded for {string.Join(", ", missing)}.");
    }
}
