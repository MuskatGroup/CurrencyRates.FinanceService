using MediatR;

namespace CurrencyRates.FinanceService.Application.Favorites.RemoveFavorite;

/// <summary>
/// Команда удаления валюты из избранного пользователя.
/// </summary>
/// <param name="UserId">Идентификатор пользователя из JWT claim <c>sub</c>.</param>
/// <param name="CurrencyId">Код валюты (например, USD).</param>
public sealed record RemoveFavoriteCommand(Guid UserId, string CurrencyId) : IRequest;
