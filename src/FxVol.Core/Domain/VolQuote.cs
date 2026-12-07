namespace FxVol.Core.Domain;

/// <summary>The vol for a single tenor and strike, read off a surface.</summary>
public sealed record VolQuote(string Pair, string Tenor, double Strike, double Vol, DateTime AsOf);
