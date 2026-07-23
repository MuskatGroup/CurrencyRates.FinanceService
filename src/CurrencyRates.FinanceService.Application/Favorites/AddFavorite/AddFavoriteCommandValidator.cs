using FluentValidation;

namespace CurrencyRates.FinanceService.Application.Favorites.AddFavorite;

public sealed class AddFavoriteCommandValidator : AbstractValidator<AddFavoriteCommand>
{
    public AddFavoriteCommandValidator()
    {
        RuleFor(command => command.UserId).NotEmpty();
        RuleFor(command => command.CurrencyId)
            .NotEmpty()
            .MaximumLength(16);
    }
}
