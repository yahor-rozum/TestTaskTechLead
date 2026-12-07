using FxVol.Core.Domain;
using FxVol.Core.Services;

namespace FxVol.Tests.Core;

public class QuoteValidatorTests
{
    [Fact]
    public void Validate_AcceptsWellFormedQuotes()
    {
        var quotes = new[] { new MarketQuote("1M", 1.08, 7.2), new MarketQuote("3M", 1.08, 7.05) };

        Assert.Empty(QuoteValidator.Validate(quotes));
    }

    [Theory]
    [InlineData(0.05)]
    [InlineData(250.0)]
    [InlineData(double.NaN)]
    public void Validate_RejectsVolOutsideRange(double vol)
    {
        var errors = QuoteValidator.Validate([new MarketQuote("1M", 1.08, vol)]);

        Assert.Single(errors);
    }

    [Fact]
    public void Validate_RejectsBadTenorAndStrike()
    {
        var errors = QuoteValidator.Validate([new MarketQuote("7X", -1, 7.2)]);

        Assert.Equal(2, errors.Count);
    }

    [Fact]
    public void Validate_RejectsDuplicates()
    {
        var errors = QuoteValidator.Validate([new MarketQuote("1M", 1.08, 7.2), new MarketQuote("1m", 1.08, 7.3)]);

        Assert.Contains(errors, e => e.StartsWith("Duplicate"));
    }

    [Fact]
    public void Validate_RejectsEmpty()
    {
        Assert.NotEmpty(QuoteValidator.Validate([]));
        Assert.NotEmpty(QuoteValidator.Validate(null));
    }
}
