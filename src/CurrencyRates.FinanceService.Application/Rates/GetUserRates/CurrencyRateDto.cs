namespace CurrencyRates.FinanceService.Application.Rates.GetUserRates;

/// <summary>
/// DTO курса избранной валюты для ответа API.
/// </summary>
/// <param name="CurrencyId">Код валюты (CharCode).</param>
/// <param name="Name">Наименование валюты.</param>
/// <param name="Rate">Курс к рублю.</param>
public sealed record CurrencyRateDto(string CurrencyId, string Name, decimal Rate);
