// Test scaffolding: stands in for the database in local runs and tests. Leave as is.
using System.Collections.Concurrent;
using FxVol.Core.Abstractions;
using FxVol.Core.Domain;

namespace FxVol.Infrastructure.Fakes;

public sealed class InMemoryVolSurfaceStore : IVolSurfaceStore
{
    private readonly ConcurrentDictionary<string, VolSurface> _surfaces = new(StringComparer.OrdinalIgnoreCase);

    public Task<VolSurface?> GetAsync(string pair, CancellationToken cancellationToken = default) =>
        Task.FromResult(_surfaces.GetValueOrDefault(pair));

    public Task<IReadOnlyCollection<VolSurface>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyCollection<VolSurface>>(_surfaces.Values.OrderBy(s => s.Pair).ToList());

    public Task SaveAsync(VolSurface surface, CancellationToken cancellationToken = default)
    {
        _surfaces[surface.Pair] = surface;
        return Task.CompletedTask;
    }
}
