namespace CurrencyRates.FinanceService.Domain.Exceptions;

public sealed class InvalidUserClaimException : Exception
{
    public InvalidUserClaimException()
        : base("User id claim is missing or invalid.")
    {
    }
}
