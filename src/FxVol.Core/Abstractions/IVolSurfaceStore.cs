using FxVol.Core.Domain;

namespace FxVol.Core.Abstractions;

public interface IVolSurfaceStore
{
    Task<VolSurface?> GetAsync(string pair, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<VolSurface>> GetAllAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(VolSurface surface, CancellationToken cancellationToken = default);
}
