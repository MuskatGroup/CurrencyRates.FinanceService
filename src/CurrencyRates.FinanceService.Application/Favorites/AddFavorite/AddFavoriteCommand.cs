using MediatR;

namespace CurrencyRates.FinanceService.Application.Favorites.AddFavorite;

/// <summary>
/// Команда добавления валюты в избранное пользователя.
/// </summary>
/// <param name="UserId">Идентификатор пользователя из JWT claim <c>sub</c>.</param>
/// <param name="CurrencyId">Код валюты (например, USD).</param>
public sealed record AddFavoriteCommand(Guid UserId, string CurrencyId) : IRequest;
