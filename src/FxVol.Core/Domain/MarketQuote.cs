namespace FxVol.Core.Domain;

/// <summary>A single quote in the format published by the upstream market data API.</summary>
public sealed record MarketQuote(string Tenor, double Strike, double Vol);

/// <summary>Every quote for one currency pair, as received from the upstream market data API.</summary>
public sealed record MarketSnapshot(string Pair, DateTime AsOf, IReadOnlyList<MarketQuote> Quotes)
{
    public VolSurface ToSurface() =>
        new(Pair, AsOf, Quotes.Select(q => new VolPoint(q.Tenor.ToUpperInvariant(), q.Strike, q.Vol / 100.0)).ToList());
}
