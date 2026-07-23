using MediatR;

namespace CurrencyRates.FinanceService.Application.Rates.GetUserRates;

public sealed record GetUserRatesQuery(Guid UserId) : IRequest<IReadOnlyList<CurrencyRateDto>>;
