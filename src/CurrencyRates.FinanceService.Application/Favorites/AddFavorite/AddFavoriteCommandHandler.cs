using CurrencyRates.FinanceService.Application.Abstractions;
using CurrencyRates.FinanceService.Domain.Exceptions;
using MediatR;

namespace CurrencyRates.FinanceService.Application.Favorites.AddFavorite;

public sealed class AddFavoriteCommandHandler(IFavoritesRepository favoritesRepository)
    : IRequestHandler<AddFavoriteCommand>
{
    public async Task Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
    {
        var currencyId = request.CurrencyId.Trim().ToUpperInvariant();

        if (!await favoritesRepository.CurrencyExistsAsync(currencyId, cancellationToken).ConfigureAwait(false))
        {
            throw new CurrencyNotFoundException(currencyId);
        }

        if (await favoritesRepository.ExistsAsync(request.UserId, currencyId, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        await favoritesRepository.AddAsync(request.UserId, currencyId, cancellationToken).ConfigureAwait(false);
    }
}
