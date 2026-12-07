namespace FxVol.Core.Domain;

/// <summary>All quoted points for one currency pair at a point in time.</summary>
public sealed record VolSurface(string Pair, DateTime AsOf, IReadOnlyList<VolPoint> Points)
{
    public IReadOnlyList<string> Tenors =>
        Points.Select(p => p.Tenor)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(TenorComparer.Instance)
            .ToList();

    public IReadOnlyList<VolPoint> Smile(string tenor) =>
        Points.Where(p => string.Equals(p.Tenor, tenor, StringComparison.OrdinalIgnoreCase))
            .OrderBy(p => p.Strike)
            .ToList();
}
