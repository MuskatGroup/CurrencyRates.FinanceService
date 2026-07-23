using MediatR;

namespace CurrencyRates.FinanceService.Application.Favorites.AddFavorite;

public sealed record AddFavoriteCommand(Guid UserId, string CurrencyId) : IRequest;
