using FxVol.Core.Domain;

namespace FxVol.Core.Services;

public static class QuoteValidator
{
    public const double MinVolPercent = 0.1;
    public const double MaxVolPercent = 200.0;

    public static IReadOnlyList<string> Validate(IReadOnlyList<MarketQuote>? quotes)
    {
        if (quotes is null || quotes.Count == 0)
        {
            return ["At least one quote is required."];
        }

        var errors = new List<string>();
        for (var i = 0; i < quotes.Count; i++)
        {
            var quote = quotes[i];
            if (!Tenor.TryParse(quote.Tenor, out _))
            {
                errors.Add($"quotes[{i}]: '{quote.Tenor}' is not a valid tenor.");
            }

            if (!double.IsFinite(quote.Strike) || quote.Strike <= 0)
            {
                errors.Add($"quotes[{i}]: strike must be a positive number.");
            }

            if (!double.IsFinite(quote.Vol) || quote.Vol < MinVolPercent || quote.Vol > MaxVolPercent)
            {
                errors.Add($"quotes[{i}]: vol {quote.Vol} is outside {MinVolPercent} to {MaxVolPercent}.");
            }
        }

        var duplicates = quotes
            .Where(q => q.Tenor is not null)
            .GroupBy(q => (Tenor: q.Tenor.Trim().ToUpperInvariant(), q.Strike))
            .Where(g => g.Count() > 1)
            .Select(g => $"Duplicate quote for {g.Key.Tenor} @ {g.Key.Strike}.");

        errors.AddRange(duplicates);
        return errors;
    }
}
