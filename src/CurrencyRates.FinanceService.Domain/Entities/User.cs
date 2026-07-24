namespace CurrencyRates.FinanceService.Domain.Entities;

/// <summary>
/// Пользователь системы с коллекцией избранных валют.
/// </summary>
public sealed class User
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}
