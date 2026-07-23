using MediatR;

namespace CurrencyRates.FinanceService.Application.Favorites.RemoveFavorite;

public sealed record RemoveFavoriteCommand(Guid UserId, string CurrencyId) : IRequest;
