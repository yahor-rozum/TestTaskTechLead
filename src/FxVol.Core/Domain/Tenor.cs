using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace FxVol.Core.Domain;

public enum TenorUnit
{
    Day,
    Week,
    Month,
    Year
}

/// <summary>
/// A time period written as a count and a unit, for example 1W, 3M or 10Y.
/// A week counts as 7 days, a month as 30 and a year as 365.
/// </summary>
public sealed record Tenor(int Count, TenorUnit Unit)
{
    public int Days => Unit switch
    {
        TenorUnit.Day => Count,
        TenorUnit.Week => Count * 7,
        TenorUnit.Month => Count * 30,
        TenorUnit.Year => Count * 365,
        _ => throw new ArgumentOutOfRangeException(nameof(Unit), Unit, null)
    };

    public static Tenor Parse(string value) =>
        TryParse(value, out var tenor)
            ? tenor
            : throw new FormatException($"'{value}' is not a valid tenor.");

    public static bool TryParse([NotNullWhen(true)] string? value, [NotNullWhen(true)] out Tenor? tenor)
    {
        tenor = null;
        var text = value?.Trim().ToUpperInvariant();
        if (text is null || text.Length < 2)
        {
            return false;
        }

        TenorUnit? unit = text[^1] switch
        {
            'D' => TenorUnit.Day,
            'W' => TenorUnit.Week,
            'M' => TenorUnit.Month,
            'Y' => TenorUnit.Year,
            _ => null
        };

        if (unit is null
            || !int.TryParse(text[..^1], NumberStyles.None, CultureInfo.InvariantCulture, out var count)
            || count <= 0)
        {
            return false;
        }

        tenor = new Tenor(count, unit.Value);
        return true;
    }

    public override string ToString() => Unit switch
    {
        TenorUnit.Day => $"{Count}D",
        TenorUnit.Week => $"{Count}W",
        TenorUnit.Month => $"{Count}M",
        _ => $"{Count}Y"
    };
}
