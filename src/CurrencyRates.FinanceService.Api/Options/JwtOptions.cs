namespace CurrencyRates.FinanceService.Api.Options;

/// <summary>
/// Параметры выпуска и проверки JWT из секции конфигурации <c>Jwt</c>.
/// </summary>
public sealed class JwtOptions
{
    /// <summary>
    /// Имя секции конфигурации.
    /// </summary>
    public const string SectionName = "Jwt";

    /// <summary>
    /// Издатель токена (claim <c>iss</c>).
    /// </summary>
    public string Issuer { get; set; } = string.Empty;

    /// <summary>
    /// Аудитория токена (claim <c>aud</c>).
    /// </summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Симметричный ключ подписи JWT.
    /// </summary>
    public string SecretKey { get; set; } = string.Empty;
}
