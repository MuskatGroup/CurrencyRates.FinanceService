using CurrencyRates.FinanceService.Application.Rates.GetUserRates;

namespace CurrencyRates.FinanceService.Application.Abstractions;

public interface IRatesRepository
{
    Task<IReadOnlyList<CurrencyRateDto>> GetRatesByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
