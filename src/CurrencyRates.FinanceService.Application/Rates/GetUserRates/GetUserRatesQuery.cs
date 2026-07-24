using MediatR;

namespace CurrencyRates.FinanceService.Application.Rates.GetUserRates;

/// <summary>
/// Запрос курсов валют из избранного текущего пользователя.
/// </summary>
/// <param name="UserId">Идентификатор пользователя из JWT claim <c>sub</c>.</param>
public sealed record GetUserRatesQuery(Guid UserId) : IRequest<IReadOnlyList<CurrencyRateDto>>;
