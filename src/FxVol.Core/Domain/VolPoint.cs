namespace FxVol.Core.Domain;

/// <summary>One quoted point on a surface.</summary>
public sealed record VolPoint(string Tenor, double Strike, double Vol);
