using CurrencyRates.FinanceService.Application.Abstractions;
using CurrencyRates.FinanceService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.FinanceService.Infrastructure.Persistence.Repositories;

/// <summary>
/// Реализация <see cref="IFavoritesRepository"/> на EF Core.
/// </summary>
public sealed class FavoritesRepository(FinanceDbContext dbContext) : IFavoritesRepository
{
    /// <inheritdoc />
    public Task<bool> CurrencyExistsAsync(string currencyId, CancellationToken cancellationToken = default)
    {
        return dbContext.Currencies.AsNoTracking()
            .AnyAsync(currency => currency.Id == currencyId, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ExistsAsync(Guid userId, string currencyId, CancellationToken cancellationToken = default)
    {
        return dbContext.Favorites.AsNoTracking()
            .AnyAsync(
                favorite => favorite.UserId == userId && favorite.CurrencyId == currencyId,
                cancellationToken);
    }

    /// <inheritdoc />
    public async Task AddAsync(Guid userId, string currencyId, CancellationToken cancellationToken = default)
    {
        dbContext.Favorites.Add(new Favorite
        {
            UserId = userId,
            CurrencyId = currencyId
        });

        await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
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
