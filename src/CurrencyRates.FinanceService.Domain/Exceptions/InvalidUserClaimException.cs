namespace CurrencyRates.FinanceService.Domain.Exceptions;

/// <summary>
/// Исключение при отсутствии или неверном формате claim идентификатора пользователя в JWT.
/// </summary>
public sealed class InvalidUserClaimException : Exception
{
    /// <summary>
    /// Создаёт исключение с сообщением о некорректном claim пользователя.
    /// </summary>
    public InvalidUserClaimException()
        : base("User id claim is missing or invalid.")
    {
    }
}
