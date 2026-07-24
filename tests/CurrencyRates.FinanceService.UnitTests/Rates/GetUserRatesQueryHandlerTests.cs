using CurrencyRates.FinanceService.Application.Abstractions;
using CurrencyRates.FinanceService.Application.Rates.GetUserRates;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace CurrencyRates.FinanceService.UnitTests.Rates;

public sealed class GetUserRatesQueryHandlerTests
{
    private readonly IRatesRepository _ratesRepository = Substitute.For<IRatesRepository>();
    private readonly GetUserRatesQueryHandler _handler;

    public GetUserRatesQueryHandlerTests()
    {
        _handler = new GetUserRatesQueryHandler(
            _ratesRepository,
            NullLogger<GetUserRatesQueryHandler>.Instance);
    }

    [Fact]
    public async Task Handle_UserWithFavorites_ReturnsRates()
    {
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var expected = new List<CurrencyRateDto>
        {
            new("EUR", "Euro", 98.20m),
            new("USD", "US Dollar", 90.50m)
        };

        _ratesRepository
            .GetRatesByUserIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(expected);

        var result = await _handler.Handle(new GetUserRatesQuery(userId), CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, rate => rate.CurrencyId == "USD");
        Assert.Contains(result, rate => rate.CurrencyId == "EUR");
        await _ratesRepository.Received(1).GetRatesByUserIdAsync(userId, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_UserWithoutFavorites_ReturnsEmptyList()
    {
        var userId = Guid.NewGuid();
        _ratesRepository
            .GetRatesByUserIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(Array.Empty<CurrencyRateDto>());

        var result = await _handler.Handle(new GetUserRatesQuery(userId), CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_FavoriteWithoutMatchingCurrency_ReturnsOnlyFoundRates()
    {
        var userId = Guid.NewGuid();
        var expected = new List<CurrencyRateDto>
        {
            new("USD", "US Dollar", 90.50m)
        };

        // Repository uses inner join — missing currencies are not returned.
        _ratesRepository
            .GetRatesByUserIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(expected);

        var result = await _handler.Handle(new GetUserRatesQuery(userId), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("USD", result[0].CurrencyId);
    }
}
