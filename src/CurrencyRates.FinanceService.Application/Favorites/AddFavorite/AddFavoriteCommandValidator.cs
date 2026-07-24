using FluentValidation;

namespace CurrencyRates.FinanceService.Application.Favorites.AddFavorite;

/// <summary>
/// Правила валидации команды добавления валюты в избранное.
/// </summary>
public sealed class AddFavoriteCommandValidator : AbstractValidator<AddFavoriteCommand>
{
    /// <summary>
    /// Настраивает ограничения для идентификатора пользователя и кода валюты.
    /// </summary>
    public AddFavoriteCommandValidator()
    {
        RuleFor(command => command.UserId).NotEmpty();
        RuleFor(command => command.CurrencyId)
            .NotEmpty()
            .MaximumLength(16);
    }
}
