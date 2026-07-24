namespace CurrencyRates.FinanceService.Application.Abstractions;

/// <summary>
/// Репозиторий для управления избранными валютами пользователя.
/// </summary>
public interface IFavoritesRepository
{
    /// <summary>
    /// Проверяет существование валюты по идентификатору.
    /// </summary>
    /// <param name="currencyId">Код валюты.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns><c>true</c>, если валюта существует в справочнике.</returns>
    Task<bool> CurrencyExistsAsync(string currencyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверяет, добавлена ли валюта в избранное пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="currencyId">Код валюты.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns><c>true</c>, если запись избранного уже существует.</returns>
    Task<bool> ExistsAsync(Guid userId, string currencyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавляет валюту в избранное пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="currencyId">Код валюты.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task AddAsync(Guid userId, string currencyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаляет валюту из избранного пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="currencyId">Код валюты.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task RemoveAsync(Guid userId, string currencyId, CancellationToken cancellationToken = default);
}
