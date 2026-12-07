using System.ComponentModel.DataAnnotations;

namespace FxVol.Core.Options;

public sealed class MarketDataOptions
{
    public const string SectionName = "MarketData";

    [Required, MinLength(1)]
    public List<string> Pairs { get; set; } = [];

    [Range(1, 1440)]
    public int RefreshIntervalMinutes { get; set; } = 5;

    [Range(1, 64)]
    public int MaxRefreshParallelism { get; set; } = 4;

    [Range(1, 1440)]
    public int CacheSlidingExpirationMinutes { get; set; } = 30;

    public bool IsSupported(string pair) => Pairs.Contains(pair, StringComparer.OrdinalIgnoreCase);
}
