using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CurrencyRates.FinanceService.Api.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CurrencyRates.FinanceService.Api.Auth;

/// <summary>
/// Dev-only сервис выпуска JWT для локальной отладки без UserService.
/// </summary>
public sealed class DevTokenService(IOptions<JwtOptions> jwtOptions)
{
    /// <summary>
    /// Создаёт JWT с claims указанного пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя (claim <c>sub</c>).</param>
    /// <param name="userName">Имя пользователя.</param>
    /// <returns>Подписанная строка JWT.</returns>
    public string CreateToken(Guid userId, string userName)
    {
        var options = jwtOptions.Value;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, userName),
            new Claim(ClaimTypes.Name, userName)
        };

        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
