using FxVol.Core.Domain;

namespace FxVol.Tests.Core;

public class TenorTests
{
    [Theory]
    [InlineData("1D", 1)]
    [InlineData("1W", 7)]
    [InlineData("2W", 14)]
    [InlineData("1M", 30)]
    [InlineData("3M", 90)]
    [InlineData("1Y", 365)]
    [InlineData("10Y", 3650)]
    public void Parse_ReturnsCalendarDays(string text, int expectedDays)
    {
        Assert.Equal(expectedDays, Tenor.Parse(text).Days);
    }

    [Theory]
    [InlineData("3m", "3M")]
    [InlineData(" 1y ", "1Y")]
    public void Parse_IsCaseAndWhitespaceTolerant(string text, string expected)
    {
        Assert.Equal(expected, Tenor.Parse(text).ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("M")]
    [InlineData("0M")]
    [InlineData("-1M")]
    [InlineData("3X")]
    [InlineData("1.5Y")]
    public void TryParse_RejectsInvalidInput(string text)
    {
        Assert.False(Tenor.TryParse(text, out _));
        Assert.Throws<FormatException>(() => Tenor.Parse(text));
    }

    [Fact]
    public void TenorComparer_SortsTenorLabels()
    {
        var tenors = new[] { "6M", "1Y", "1W", "2Y", "1M", "3M" };

        var ordered = tenors.Order(TenorComparer.Instance).ToArray();

        Assert.Equal(new[] { "1W", "1M", "3M", "6M", "1Y", "2Y" }, ordered);
    }
}
