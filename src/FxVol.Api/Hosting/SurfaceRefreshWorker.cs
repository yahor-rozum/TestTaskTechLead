using FxVol.Core.Options;
using FxVol.Core.Services;
using Microsoft.Extensions.Options;

namespace FxVol.Api.Hosting;

/// <summary>Loads every surface before the app takes traffic, then reloads them on a timer.</summary>
public sealed class SurfaceRefreshWorker(
    ISurfaceRefreshService refresh,
    IOptions<MarketDataOptions> options,
    ILogger<SurfaceRefreshWorker> logger) : BackgroundService
{
    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        await RefreshAsync(cancellationToken);
        await base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(options.Value.RefreshIntervalMinutes));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RefreshAsync(stoppingToken);
        }
    }

    private async Task RefreshAsync(CancellationToken cancellationToken)
    {
        try
        {
            var result = await refresh.RefreshAllAsync(cancellationToken);
            logger.LogInformation("Scheduled refresh loaded {Pairs}", result.Pairs);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Scheduled surface refresh failed");
        }
    }
}
