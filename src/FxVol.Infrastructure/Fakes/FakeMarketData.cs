// Test scaffolding: seed data served by FakeMarketDataHandler. Leave as is.
namespace FxVol.Infrastructure.Fakes;

public static class FakeMarketData
{
    public static readonly string[] Tenors = ["1W", "1M", "3M", "6M", "1Y", "2Y", "5Y", "10Y"];

    private static readonly Dictionary<string, PairSeed> Seeds = new(StringComparer.OrdinalIgnoreCase)
    {
        ["EURUSD"] = new(
            Strikes: [1.02, 1.05, 1.08, 1.11, 1.14],
            MiddleStrikeVols: [7.45, 7.20, 7.05, 7.10, 7.30, 7.65, 8.10, 8.45],
            Tilt: -0.10, Curve: 0.15, PublishLag: TimeSpan.FromSeconds(20), Latency: TimeSpan.FromMilliseconds(20)),
        ["USDJPY"] = new(
            Strikes: [140, 145, 150, 155, 160],
            MiddleStrikeVols: [10.80, 10.35, 10.10, 10.05, 10.20, 10.55, 11.10, 11.60],
            Tilt: -0.40, Curve: 0.25, PublishLag: TimeSpan.FromSeconds(35), Latency: TimeSpan.FromMilliseconds(45)),
        ["EURGBP"] = new(
            Strikes: [0.81, 0.83, 0.85, 0.87, 0.89],
            MiddleStrikeVols: [5.20, 5.05, 5.15, 5.35, 5.60, 5.90, 6.30, 6.65],
            Tilt: 0.05, Curve: 0.12, PublishLag: TimeSpan.FromMinutes(95), Latency: TimeSpan.FromMilliseconds(70)),
        ["GBPUSD"] = new(
            Strikes: [1.19, 1.23, 1.27, 1.31, 1.35],
            MiddleStrikeVols: [8.10, 7.85, 7.70, 7.80, 8.00, 8.35, 8.80, 9.20],
            Tilt: -0.15, Curve: 0.18, PublishLag: TimeSpan.FromSeconds(15), Latency: TimeSpan.FromMilliseconds(95)),
    };

    public static IReadOnlyCollection<string> Pairs => Seeds.Keys;

    public static TimeSpan LatencyFor(string pair) =>
        Seeds.TryGetValue(pair, out var seed) ? seed.Latency : TimeSpan.FromMilliseconds(10);

    public static bool TryCreateResponse(string pair, DateTime utcNow, out object? response)
    {
        response = null;
        if (!Seeds.TryGetValue(pair, out var seed))
        {
            return false;
        }

        var quotes = new List<object>();
        for (var t = 0; t < Tenors.Length; t++)
        {
            for (var k = 0; k < seed.Strikes.Length; k++)
            {
                var stepsFromMiddle = k - seed.Strikes.Length / 2;
                var vol = seed.MiddleStrikeVols[t] + seed.Tilt * stepsFromMiddle + seed.Curve * stepsFromMiddle * stepsFromMiddle;
                quotes.Add(new { tenor = Tenors[t], strike = seed.Strikes[k], vol = Math.Round(vol, 2) });
            }
        }

        response = new { pair = pair.ToUpperInvariant(), asOf = utcNow - seed.PublishLag, quotes };
        return true;
    }

    private sealed record PairSeed(double[] Strikes, double[] MiddleStrikeVols, double Tilt, double Curve, TimeSpan PublishLag, TimeSpan Latency);
}
