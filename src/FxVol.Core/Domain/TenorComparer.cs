namespace FxVol.Core.Domain;

public sealed class TenorComparer : IComparer<string>
{
    private const string UnitOrder = "DWMY";

    public static readonly TenorComparer Instance = new();

    public int Compare(string? x, string? y)
    {
        if (ReferenceEquals(x, y))
        {
            return 0;
        }

        if (x is null)
        {
            return -1;
        }

        if (y is null)
        {
            return 1;
        }

        var byUnit = UnitRank(x).CompareTo(UnitRank(y));
        return byUnit != 0 ? byUnit : string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
    }

    private static int UnitRank(string tenor) =>
        UnitOrder.IndexOf(char.ToUpperInvariant(tenor.Trim()[^1]));
}
