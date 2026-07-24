using CurrencyRates.FinanceService.Application.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CurrencyRates.FinanceService.Application.Favorites.RemoveFavorite;

/// <summary>
/// Удаляет валюту из избранного пользователя (идемпотентно).
/// </summary>
public sealed class RemoveFavoriteCommandHandler(
    IFavoritesRepository favoritesRepository,
    ILogger<RemoveFavoriteCommandHandler> logger)
    : IRequestHandler<RemoveFavoriteCommand>
{
    /// <inheritdoc />
    public async Task Handle(RemoveFavoriteCommand request, CancellationToken cancellationToken)
    {
        var currencyId = request.CurrencyId.Trim().ToUpperInvariant();
        await favoritesRepository.RemoveAsync(request.UserId, currencyId, cancellationToken).ConfigureAwait(false);
        logger.LogInformation(
            "Favorite removed. UserId={UserId} CurrencyId={CurrencyId}",
            request.UserId,
            currencyId);
    }
}
