using FxVol.Core.Abstractions;
using FxVol.Core.Domain;
using Microsoft.Extensions.Logging;

namespace FxVol.Core.Services;

public interface ISurfaceService
{
    Task<IReadOnlyCollection<VolSurface>> GetAllAsync(CancellationToken cancellationToken);

    Task<VolSurface?> GetSurfaceAsync(string pair, CancellationToken cancellationToken);

    Task<VolQuote> GetVolAsync(string pair, string tenor, double strike, CancellationToken cancellationToken);

    Task<UploadResult> UploadAsync(string pair, IReadOnlyList<MarketQuote> quotes, CancellationToken cancellationToken);
}

public sealed record UploadResult(VolSurface? Surface, IReadOnlyList<string> Errors)
{
    public bool Succeeded => Surface is not null;
}

public sealed class SurfaceService : ISurfaceService
{
    private readonly IVolSurfaceStore _store;
    private readonly ISurfaceCache _cache;
    private readonly ILogger<SurfaceService> _logger;
    private readonly VolInterpolator _interpolator = new();

    public SurfaceService(IVolSurfaceStore store, ISurfaceCache cache, ILogger<SurfaceService> logger)
    {
        _store = store;
        _cache = cache;
        _logger = logger;
    }

    public Task<IReadOnlyCollection<VolSurface>> GetAllAsync(CancellationToken cancellationToken) =>
        _store.GetAllAsync(cancellationToken);

    public async Task<VolSurface?> GetSurfaceAsync(string pair, CancellationToken cancellationToken)
    {
        if (_cache.TryGet(pair, out var cached))
        {
            return cached;
        }

        var surface = await _store.GetAsync(pair, cancellationToken);
        if (surface is not null)
        {
            _cache.Set(surface);
        }

        return surface;
    }

    public async Task<VolQuote> GetVolAsync(string pair, string tenor, double strike, CancellationToken cancellationToken)
    {
        var surface = await GetSurfaceAsync(pair, cancellationToken)
            ?? throw new InvalidOperationException($"No surface loaded for {pair}.");

        var parsed = Tenor.Parse(tenor);
        var vol = _interpolator.Interpolate(surface, parsed, strike);

        _logger.LogTrace("Read {Pair} {Tenor} @ {Strike} = {Vol}", pair, parsed, strike, vol);
        return new VolQuote(pair, parsed.ToString(), strike, vol, surface.AsOf);
    }

    public async Task<UploadResult> UploadAsync(string pair, IReadOnlyList<MarketQuote> quotes, CancellationToken cancellationToken)
    {
        var errors = QuoteValidator.Validate(quotes);
        if (errors.Count > 0)
        {
            _logger.LogWarning("Rejected upload for {Pair} with {ErrorCount} errors", pair, errors.Count);
            return new UploadResult(null, errors);
        }

        var points = quotes
            .Select(q => new VolPoint(q.Tenor.Trim().ToUpperInvariant(), q.Strike, q.Vol))
            .ToList();
        var surface = new VolSurface(pair, DateTime.Now, points);

        await _store.SaveAsync(surface, cancellationToken);
        _cache.Remove(pair);

        _logger.LogInformation("Uploaded {PointCount} quotes for {Pair}", points.Count, pair);
        return new UploadResult(surface, []);
    }
}
