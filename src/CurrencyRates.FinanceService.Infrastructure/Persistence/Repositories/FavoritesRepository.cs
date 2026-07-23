using CurrencyRates.FinanceService.Application.Abstractions;
using CurrencyRates.FinanceService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.FinanceService.Infrastructure.Persistence.Repositories;

public sealed class FavoritesRepository(FinanceDbContext dbContext) : IFavoritesRepository
{
    public Task<bool> CurrencyExistsAsync(string currencyId, CancellationToken cancellationToken = default)
    {
        return dbContext.Currencies.AsNoTracking()
            .AnyAsync(currency => currency.Id == currencyId, cancellationToken);
    }

    public Task<bool> ExistsAsync(Guid userId, string currencyId, CancellationToken cancellationToken = default)
    {
        return dbContext.Favorites.AsNoTracking()
            .AnyAsync(
                favorite => favorite.UserId == userId && favorite.CurrencyId == currencyId,
                cancellationToken);
    }

    public async Task AddAsync(Guid userId, string currencyId, CancellationToken cancellationToken = default)
    {
        dbContext.Favorites.Add(new Favorite
        {
            UserId = userId,
            CurrencyId = currencyId
        });

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task RemoveAsync(Guid userId, string currencyId, CancellationToken cancellationToken = default)
    {
        var favorite = await dbContext.Favorites
            .FirstOrDefaultAsync(
                item => item.UserId == userId && item.CurrencyId == currencyId,
                cancellationToken)
            .ConfigureAwait(false);

        if (favorite is null)
        {
            return;
        }

        dbContext.Favorites.Remove(favorite);
        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
