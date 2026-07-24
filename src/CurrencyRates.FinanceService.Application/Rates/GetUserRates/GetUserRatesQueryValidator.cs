using FluentValidation;

namespace CurrencyRates.FinanceService.Application.Rates.GetUserRates;

/// <summary>
/// Правила валидации запроса курсов валют пользователя.
/// </summary>
public sealed class GetUserRatesQueryValidator : AbstractValidator<GetUserRatesQuery>
{
    /// <summary>
    /// Требует непустой идентификатор пользователя.
    /// </summary>
    public GetUserRatesQueryValidator()
    {
        RuleFor(query => query.UserId)
            .NotEmpty()
            .WithMessage("UserId must not be empty.");
    }
}
