using CurrencyRates.FinanceService.Application.Rates.GetUserRates;

namespace CurrencyRates.FinanceService.UnitTests.Rates;

public sealed class GetUserRatesQueryValidatorTests
{
    private readonly GetUserRatesQueryValidator _validator = new();

    [Fact]
    public void Validate_EmptyUserId_ReturnsValidationError()
    {
        var result = _validator.Validate(new GetUserRatesQuery(Guid.Empty));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(GetUserRatesQuery.UserId));
    }

    [Fact]
    public void Validate_ValidUserId_Passes()
    {
        var result = _validator.Validate(new GetUserRatesQuery(Guid.NewGuid()));

        Assert.True(result.IsValid);
    }
}
