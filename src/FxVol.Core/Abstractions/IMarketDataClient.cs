using FxVol.Core.Domain;

namespace FxVol.Core.Abstractions;

public interface IMarketDataClient
{
    Task<MarketSnapshot?> GetSnapshotAsync(string pair, CancellationToken cancellationToken = default);
}
