namespace CurrencyRates.FinanceService.Infrastructure.Options;

public sealed class SeedOptions
{
    public const string SectionName = "Seed";

    public bool Enabled { get; set; }

    public Guid TestUserId { get; set; } = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public string TestUserName { get; set; } = "demo";
}
