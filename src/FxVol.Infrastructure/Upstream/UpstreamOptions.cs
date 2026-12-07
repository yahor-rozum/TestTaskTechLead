using System.ComponentModel.DataAnnotations;

namespace FxVol.Infrastructure.Upstream;

public sealed class UpstreamOptions
{
    public const string SectionName = "Upstream";

    [Required, Url]
    public string BaseUrl { get; set; } = string.Empty;

    [Required]
    public string ApiKey { get; set; } = string.Empty;

    [Range(1, 120)]
    public int TimeoutSeconds { get; set; } = 10;

    /// <summary>Serve upstream responses from Fakes/ instead of calling the real API.</summary>
    public bool UseFakeHandler { get; set; }
}
