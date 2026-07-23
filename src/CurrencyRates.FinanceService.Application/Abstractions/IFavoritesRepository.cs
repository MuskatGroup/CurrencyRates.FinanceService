namespace CurrencyRates.FinanceService.Application.Abstractions;

public interface IFavoritesRepository
{
    Task<bool> CurrencyExistsAsync(string currencyId, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid userId, string currencyId, CancellationToken cancellationToken = default);

    Task AddAsync(Guid userId, string currencyId, CancellationToken cancellationToken = default);

    Task RemoveAsync(Guid userId, string currencyId, CancellationToken cancellationToken = default);
}
