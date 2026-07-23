namespace CurrencyRates.FinanceService.Application.Rates.GetUserRates;

public sealed record CurrencyRateDto(string CurrencyId, string Name, decimal Rate);
