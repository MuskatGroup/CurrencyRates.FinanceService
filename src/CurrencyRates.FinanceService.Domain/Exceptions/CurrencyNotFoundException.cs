namespace CurrencyRates.FinanceService.Domain.Exceptions;

public sealed class CurrencyNotFoundException : Exception
{
    public CurrencyNotFoundException(string currencyId)
        : base($"Currency '{currencyId}' was not found.")
    {
        CurrencyId = currencyId;
    }

    public string CurrencyId { get; }
}
