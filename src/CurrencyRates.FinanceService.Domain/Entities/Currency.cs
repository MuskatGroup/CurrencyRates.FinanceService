namespace CurrencyRates.FinanceService.Domain.Entities;

/// <summary>
/// Валюта с актуальным курсом к рублю.
/// </summary>
public sealed class Currency
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public decimal Rate { get; set; }

    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}
