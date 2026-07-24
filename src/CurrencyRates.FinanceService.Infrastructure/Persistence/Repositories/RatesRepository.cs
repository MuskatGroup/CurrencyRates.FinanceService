using CurrencyRates.FinanceService.Application.Abstractions;
using CurrencyRates.FinanceService.Application.Rates.GetUserRates;
using CurrencyRates.FinanceService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.FinanceService.Infrastructure.Persistence.Repositories;

/// <summary>
/// Реализация <see cref="IRatesRepository"/> на EF Core через JOIN favorites и currency.
/// </summary>
public sealed class RatesRepository(FinanceDbContext dbContext) : IRatesRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<CurrencyRateDto>> GetRatesByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Favorites
            .AsNoTracking()
            .Where(favorite => favorite.UserId == userId)
            .Join(
                dbContext.Currencies.AsNoTracking(),
                favorite => favorite.CurrencyId,
                currency => currency.Id,
                (_, currency) => currency)
            .OrderBy(currency => currency.Id)
            .Select(currency => new CurrencyRateDto(currency.Id, currency.Name, currency.Rate))
            .ToListAsync(cancellationToken);
    }
}
