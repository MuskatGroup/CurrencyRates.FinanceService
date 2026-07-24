using CurrencyRates.FinanceService.Application.Rates.GetUserRates;

namespace CurrencyRates.FinanceService.Application.Abstractions;

/// <summary>
/// Репозиторий для получения курсов валют пользователя.
/// </summary>
public interface IRatesRepository
{
    /// <summary>
    /// Возвращает курсы валют из избранного указанного пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список DTO с курсами избранных валют; пустой список, если избранное пусто.</returns>
    Task<IReadOnlyList<CurrencyRateDto>> GetRatesByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
