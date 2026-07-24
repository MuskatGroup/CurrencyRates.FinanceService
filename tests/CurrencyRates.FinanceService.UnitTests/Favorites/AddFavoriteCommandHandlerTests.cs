using CurrencyRates.FinanceService.Application.Abstractions;
using CurrencyRates.FinanceService.Application.Favorites.AddFavorite;
using CurrencyRates.FinanceService.Domain.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace CurrencyRates.FinanceService.UnitTests.Favorites;

public sealed class AddFavoriteCommandHandlerTests
{
    private readonly IFavoritesRepository _favoritesRepository = Substitute.For<IFavoritesRepository>();
    private readonly AddFavoriteCommandHandler _handler;

    public AddFavoriteCommandHandlerTests()
    {
        _handler = new AddFavoriteCommandHandler(
            _favoritesRepository,
            NullLogger<AddFavoriteCommandHandler>.Instance);
    }

    [Fact]
    public async Task Handle_ExistingCurrency_AddsFavorite()
    {
        var userId = Guid.NewGuid();
        _favoritesRepository.CurrencyExistsAsync("USD", Arg.Any<CancellationToken>()).Returns(true);
        _favoritesRepository.ExistsAsync(userId, "USD", Arg.Any<CancellationToken>()).Returns(false);

        await _handler.Handle(new AddFavoriteCommand(userId, "usd"), CancellationToken.None);

        await _favoritesRepository.Received(1).AddAsync(userId, "USD", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_AlreadyFavorite_IsIdempotent()
    {
        var userId = Guid.NewGuid();
        _favoritesRepository.CurrencyExistsAsync("USD", Arg.Any<CancellationToken>()).Returns(true);
        _favoritesRepository.ExistsAsync(userId, "USD", Arg.Any<CancellationToken>()).Returns(true);

        await _handler.Handle(new AddFavoriteCommand(userId, "USD"), CancellationToken.None);

        await _favoritesRepository.DidNotReceive().AddAsync(Arg.Any<Guid>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_MissingCurrency_ThrowsCurrencyNotFoundException()
    {
        var userId = Guid.NewGuid();
        _favoritesRepository.CurrencyExistsAsync("XXX", Arg.Any<CancellationToken>()).Returns(false);

        await Assert.ThrowsAsync<CurrencyNotFoundException>(() =>
            _handler.Handle(new AddFavoriteCommand(userId, "XXX"), CancellationToken.None));
    }
}
