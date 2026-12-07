using FxVol.Core.Domain;
using FxVol.Core.Services;

namespace FxVol.Api.Contracts;

/// <summary>Quotes in the same format the upstream market data API publishes.</summary>
public sealed record UploadQuotesRequest(IReadOnlyList<MarketQuote>? Quotes);

public sealed record StrikeVol(double Strike, double Vol);

public sealed record TenorSlice(string Tenor, IReadOnlyList<StrikeVol> Points);

public sealed record SurfaceResponse(string Pair, DateTime AsOf, IReadOnlyList<TenorSlice> Tenors)
{
    public static SurfaceResponse From(VolSurface surface) => new(
        surface.Pair,
        surface.AsOf,
        surface.Tenors
            .Select(t => new TenorSlice(t, surface.Smile(t).Select(p => new StrikeVol(p.Strike, p.Vol)).ToList()))
            .ToList());
}

public sealed record SurfaceSummary(string Pair, DateTime AsOf, int Tenors, int Points)
{
    public static SurfaceSummary From(VolSurface surface) =>
        new(surface.Pair, surface.AsOf, surface.Tenors.Count, surface.Points.Count);
}

public sealed record PairResponse(string Pair, bool Loaded, DateTime? AsOf);

public sealed record VolResponse(string Pair, string Tenor, double Strike, double Vol, DateTime AsOf)
{
    public static VolResponse From(VolQuote quote) =>
        new(quote.Pair, quote.Tenor, quote.Strike, quote.Vol, quote.AsOf);
}

public sealed record RefreshResponse(IReadOnlyList<string> Refreshed, DateTime CompletedAt)
{
    public static RefreshResponse From(RefreshResult result) => new(result.Pairs, result.CompletedAt);
}
