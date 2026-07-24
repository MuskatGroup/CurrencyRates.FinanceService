using CurrencyRates.FinanceService.Application.Abstractions;
using CurrencyRates.FinanceService.Domain.Exceptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CurrencyRates.FinanceService.Application.Favorites.AddFavorite;

/// <summary>
/// Добавляет валюту в избранное пользователя (идемпотентно).
/// </summary>
public sealed class AddFavoriteCommandHandler(
    IFavoritesRepository favoritesRepository,
    ILogger<AddFavoriteCommandHandler> logger)
    : IRequestHandler<AddFavoriteCommand>
{
    /// <inheritdoc />
    public async Task Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
    {
        var currencyId = request.CurrencyId.Trim().ToUpperInvariant();

        if (!await favoritesRepository.CurrencyExistsAsync(currencyId, cancellationToken).ConfigureAwait(false))
        {
            logger.LogWarning(
                "Add favorite failed: currency not found. UserId={UserId} CurrencyId={CurrencyId}",
                request.UserId,
                currencyId);
            throw new CurrencyNotFoundException(currencyId);
        }

        if (await favoritesRepository.ExistsAsync(request.UserId, currencyId, cancellationToken).ConfigureAwait(false))
        {
            logger.LogInformation(
                "Add favorite skipped: already exists. UserId={UserId} CurrencyId={CurrencyId}",
                request.UserId,
                currencyId);
            return;
        }

        await favoritesRepository.AddAsync(request.UserId, currencyId, cancellationToken).ConfigureAwait(false);
        logger.LogInformation(
            "Favorite added. UserId={UserId} CurrencyId={CurrencyId}",
            request.UserId,
            currencyId);
    }
}
