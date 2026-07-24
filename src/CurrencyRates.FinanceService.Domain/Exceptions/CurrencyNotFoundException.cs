namespace CurrencyRates.FinanceService.Domain.Exceptions;

/// <summary>
/// Исключение при обращении к несуществующей валюте.
/// </summary>
public sealed class CurrencyNotFoundException : Exception
{
    /// <summary>
    /// Создаёт исключение для указанного идентификатора валюты.
    /// </summary>
    /// <param name="currencyId">Код валюты (например, USD), который не найден.</param>
    public CurrencyNotFoundException(string currencyId)
        : base($"Currency '{currencyId}' was not found.")
    {
        CurrencyId = currencyId;
    }

    /// <summary>
    /// Код валюты, которая не была найдена.
    /// </summary>
    public string CurrencyId { get; }
}
