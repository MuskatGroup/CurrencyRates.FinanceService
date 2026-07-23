using System.Security.Claims;
using CurrencyRates.FinanceService.Domain.Exceptions;

namespace CurrencyRates.FinanceService.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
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
