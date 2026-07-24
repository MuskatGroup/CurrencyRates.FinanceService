using FluentValidation;

namespace CurrencyRates.FinanceService.Application.Favorites.RemoveFavorite;

/// <summary>
/// Правила валидации команды удаления валюты из избранного.
/// </summary>
public sealed class RemoveFavoriteCommandValidator : AbstractValidator<RemoveFavoriteCommand>
{
    /// <summary>
    /// Настраивает ограничения для идентификатора пользователя и кода валюты.
    /// </summary>
    public RemoveFavoriteCommandValidator()
    {
        RuleFor(command => command.UserId).NotEmpty();
        RuleFor(command => command.CurrencyId)
            .NotEmpty()
            .MaximumLength(16);
    }
}
