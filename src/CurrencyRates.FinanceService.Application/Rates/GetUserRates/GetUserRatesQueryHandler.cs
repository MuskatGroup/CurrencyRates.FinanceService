using CurrencyRates.FinanceService.Application.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CurrencyRates.FinanceService.Application.Rates.GetUserRates;

/// <summary>
/// Возвращает курсы валют из избранного пользователя.
/// </summary>
public sealed class GetUserRatesQueryHandler(
    IRatesRepository ratesRepository,
    ILogger<GetUserRatesQueryHandler> logger)
    : IRequestHandler<GetUserRatesQuery, IReadOnlyList<CurrencyRateDto>>
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<CurrencyRateDto>> Handle(
        GetUserRatesQuery request,
        CancellationToken cancellationToken)
    {
        var rates = await ratesRepository
            .GetRatesByUserIdAsync(request.UserId, cancellationToken)
            .ConfigureAwait(false);

        logger.LogInformation(
            "User rates retrieved. UserId={UserId} Count={Count}",
            request.UserId,
            rates.Count);

        return rates;
    }
}
