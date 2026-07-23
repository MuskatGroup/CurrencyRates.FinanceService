namespace CurrencyRates.FinanceService.Domain.Entities;

public sealed class Favorite
{
    public Guid UserId { get; set; }

    public string CurrencyId { get; set; } = string.Empty;

    public User User { get; set; } = null!;

    public Currency Currency { get; set; } = null!;
}
