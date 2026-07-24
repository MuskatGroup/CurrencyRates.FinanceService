namespace CurrencyRates.FinanceService.Infrastructure.Options;

/// <summary>
/// Параметры опционального seed демо-данных из секции конфигурации <c>Seed</c>.
/// </summary>
public sealed class SeedOptions
{
    /// <summary>
    /// Имя секции конфигурации.
    /// </summary>
    public const string SectionName = "Seed";

    /// <summary>
    /// Включить ли заполнение демо-данными при старте приложения.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Идентификатор тестового пользователя для seed.
    /// </summary>
    public Guid TestUserId { get; set; } = Guid.Parse("11111111-1111-1111-1111-111111111111");

    /// <summary>
    /// Имя тестового пользователя для seed.
    /// </summary>
    public string TestUserName { get; set; } = "demo";
}
