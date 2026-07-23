using FluentValidation;

namespace CurrencyRates.FinanceService.Application.Rates.GetUserRates;

public sealed class GetUserRatesQueryValidator : AbstractValidator<GetUserRatesQuery>
{
    public GetUserRatesQueryValidator()
    {
        RuleFor(query => query.UserId)
            .NotEmpty()
            .WithMessage("UserId must not be empty.");
    }
}
