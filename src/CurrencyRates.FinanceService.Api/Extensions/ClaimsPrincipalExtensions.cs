using System.Security.Claims;
using CurrencyRates.FinanceService.Domain.Exceptions;

namespace CurrencyRates.FinanceService.Api.Extensions;

/// <summary>
/// Расширения для извлечения данных пользователя из JWT claims.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Извлекает идентификатор пользователя из claim <c>sub</c> или <see cref="ClaimTypes.NameIdentifier"/>.
    /// </summary>
    /// <param name="principal">Claims текущего авторизованного пользователя.</param>
    /// <returns>Guid пользователя из JWT.</returns>
    /// <exception cref="InvalidUserClaimException">Claim отсутствует или имеет неверный формат.</exception>
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(value) || !Guid.TryParse(value, out var userId))
        {
            throw new InvalidUserClaimException();
        }

        return userId;
    }
}
