using CurrencyRates.FinanceService.Application.Abstractions;
using MediatR;

namespace CurrencyRates.FinanceService.Application.Rates.GetUserRates;

public sealed class GetUserRatesQueryHandler(IRatesRepository ratesRepository)
    : IRequestHandler<GetUserRatesQuery, IReadOnlyList<CurrencyRateDto>>
{
    public Task<IReadOnlyList<CurrencyRateDto>> Handle(
        GetUserRatesQuery request,
        CancellationToken cancellationToken)
    {
        return ratesRepository.GetRatesByUserIdAsync(request.UserId, cancellationToken);
    }
}
