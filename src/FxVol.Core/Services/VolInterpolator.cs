using FxVol.Core.Domain;

namespace FxVol.Core.Services;

public interface IVolInterpolator
{
    double Interpolate(VolSurface surface, Tenor tenor, double strike);
}

/// <summary>
/// Reads a vol off a surface. Strikes are interpolated linearly within each tenor and held flat
/// outside the quoted strikes; tenors are then interpolated between the two surrounding quoted tenors.
/// </summary>
public sealed class VolInterpolator : IVolInterpolator
{
    public double Interpolate(VolSurface surface, Tenor tenor, double strike)
    {
        var quoted = surface.Tenors
            .Select(label => new QuotedTenor(Tenor.Parse(label), surface.Smile(label)))
            .ToList();

        if (quoted.Count == 0)
        {
            throw new InvalidOperationException($"Surface {surface.Pair} has no points.");
        }

        var exact = quoted.Find(q => q.Days == tenor.Days);
        if (exact is not null)
        {
            return exact.VolAt(strike);
        }

        var days = tenor.Days;
        if (quoted.Count == 1 || days <= quoted[0].Days)
        {
            return quoted[0].VolAt(strike);
        }

        for (var i = 1; i < quoted.Count; i++)
        {
            var lower = quoted[i - 1];
            var upper = quoted[i];
            if (days > upper.Days)
            {
                continue;
            }

            var weight = (double)(days - lower.Days) / (upper.Days - lower.Days);
            var lowerVol = lower.VolAt(strike);
            var upperVol = upper.VolAt(strike);

            // v1 + w * (v2 - v1), where w runs from 0 at the lower tenor to 1 at the upper tenor.
            return upperVol + weight * (lowerVol - upperVol);
        }

        var last = quoted[^1];
        var previous = quoted[^2];
        var slope = (last.VolAt(strike) - previous.VolAt(strike)) / (last.Days - previous.Days);
        return last.VolAt(strike) + slope * (days - last.Days);
    }

    private sealed record QuotedTenor(Tenor Tenor, IReadOnlyList<VolPoint> Smile)
    {
        public int Days => Tenor.Days;

        public double VolAt(double strike)
        {
            if (strike <= Smile[0].Strike)
            {
                return Smile[0].Vol;
            }

            for (var i = 1; i < Smile.Count; i++)
            {
                var hi = Smile[i];
                if (strike > hi.Strike)
                {
                    continue;
                }

                var lo = Smile[i - 1];
                return lo.Vol + (strike - lo.Strike) / (hi.Strike - lo.Strike) * (hi.Vol - lo.Vol);
            }

            return Smile[^1].Vol;
        }
    }
}
