using FxVol.Core.Domain;
using FxVol.Core.Services;

namespace FxVol.Tests.Core;

public class VolInterpolatorTests
{
    private readonly VolInterpolator _interpolator = new();

    private static readonly VolSurface Surface = new("EURUSD", DateTime.UtcNow,
    [
        new VolPoint("1M", 1.00, 0.10), new VolPoint("1M", 1.10, 0.09), new VolPoint("1M", 1.20, 0.10),
        new VolPoint("3M", 1.00, 0.12), new VolPoint("3M", 1.10, 0.12), new VolPoint("3M", 1.20, 0.12),
        new VolPoint("1Y", 1.00, 0.13), new VolPoint("1Y", 1.10, 0.12), new VolPoint("1Y", 1.20, 0.14),
    ]);

    [Theory]
    [InlineData("1M", 1.10, 0.09)]
    [InlineData("3M", 1.00, 0.12)]
    [InlineData("1Y", 1.20, 0.14)]
    public void Interpolate_AtQuotedPoint_ReturnsQuotedVol(string tenor, double strike, double expected)
    {
        Assert.Equal(expected, _interpolator.Interpolate(Surface, Tenor.Parse(tenor), strike), 10);
    }

    [Fact]
    public void Interpolate_BetweenStrikes_IsLinearInStrike()
    {
        var vol = _interpolator.Interpolate(Surface, Tenor.Parse("1M"), 1.05);

        Assert.Equal(0.095, vol, 10);
    }

    [Theory]
    [InlineData(0.80, 0.13)]
    [InlineData(1.50, 0.14)]
    public void Interpolate_OutsideQuotedStrikes_UsesNearestStrike(double strike, double expected)
    {
        Assert.Equal(expected, _interpolator.Interpolate(Surface, Tenor.Parse("1Y"), strike), 10);
    }

    [Fact]
    public void Interpolate_BeforeFirstTenor_UsesShortestQuotedTenor()
    {
        var vol = _interpolator.Interpolate(Surface, Tenor.Parse("1W"), 1.10);

        Assert.Equal(0.09, vol, 10);
    }

    [Fact]
    public void Interpolate_HalfwayBetweenTenors_ReturnsAverage()
    {
        var surface = new VolSurface("EURUSD", DateTime.UtcNow,
        [
            new VolPoint("1M", 1.10, 0.10),
            new VolPoint("3M", 1.10, 0.12),
        ]);

        var vol = _interpolator.Interpolate(surface, Tenor.Parse("2M"), 1.10);

        Assert.Equal(0.11, vol, 10);
    }

    [Fact]
    public void Interpolate_BetweenTenors_UsesSurroundingQuotedTenors()
    {
        var surface = new VolSurface("EURUSD", DateTime.UtcNow,
        [
            new VolPoint("1M", 1.10, 0.10),
            new VolPoint("5M", 1.10, 0.20),
        ]);

        var vol = _interpolator.Interpolate(surface, Tenor.Parse("2M"), 1.10);

        Assert.Equal(0.175, vol, 10);
    }
}
