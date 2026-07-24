using CurrencyRates.FinanceService.Application.Abstractions;
using CurrencyRates.FinanceService.Application.Favorites.RemoveFavorite;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace CurrencyRates.FinanceService.UnitTests.Favorites;

public sealed class RemoveFavoriteCommandHandlerTests
{
    private readonly IFavoritesRepository _favoritesRepository = Substitute.For<IFavoritesRepository>();
    private readonly RemoveFavoriteCommandHandler _handler;

    public RemoveFavoriteCommandHandlerTests()
    {
        _handler = new RemoveFavoriteCommandHandler(
            _favoritesRepository,
            NullLogger<RemoveFavoriteCommandHandler>.Instance);
    }

    [Fact]
    public async Task Handle_CallsRemoveWithNormalizedCurrencyId()
    {
        var userId = Guid.NewGuid();

        await _handler.Handle(new RemoveFavoriteCommand(userId, "eur"), CancellationToken.None);

        await _favoritesRepository.Received(1).RemoveAsync(userId, "EUR", Arg.Any<CancellationToken>());
    }
}
