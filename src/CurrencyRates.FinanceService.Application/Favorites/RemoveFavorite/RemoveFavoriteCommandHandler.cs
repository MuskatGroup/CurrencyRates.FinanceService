using CurrencyRates.FinanceService.Application.Abstractions;
using MediatR;

namespace CurrencyRates.FinanceService.Application.Favorites.RemoveFavorite;

public sealed class RemoveFavoriteCommandHandler(IFavoritesRepository favoritesRepository)
    : IRequestHandler<RemoveFavoriteCommand>
{
    public async Task Handle(RemoveFavoriteCommand request, CancellationToken cancellationToken)
    {
        var currencyId = request.CurrencyId.Trim().ToUpperInvariant();
        await favoritesRepository.RemoveAsync(request.UserId, currencyId, cancellationToken).ConfigureAwait(false);
    }
}
