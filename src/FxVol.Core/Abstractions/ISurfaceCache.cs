using System.Diagnostics.CodeAnalysis;
using FxVol.Core.Domain;

namespace FxVol.Core.Abstractions;

public interface ISurfaceCache
{
    bool TryGet(string pair, [NotNullWhen(true)] out VolSurface? surface);

    void Set(VolSurface surface);

    void Remove(string pair);
}
