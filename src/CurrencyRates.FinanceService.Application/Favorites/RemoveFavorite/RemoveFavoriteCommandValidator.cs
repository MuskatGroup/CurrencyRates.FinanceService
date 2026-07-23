using FluentValidation;

namespace CurrencyRates.FinanceService.Application.Favorites.RemoveFavorite;

public sealed class RemoveFavoriteCommandValidator : AbstractValidator<RemoveFavoriteCommand>
{
    public RemoveFavoriteCommandValidator()
    {
        RuleFor(command => command.UserId).NotEmpty();
        RuleFor(command => command.CurrencyId)
            .NotEmpty()
            .MaximumLength(16);
    }
}
