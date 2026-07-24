using CurrencyRates.FinanceService.Api.Auth;
using CurrencyRates.FinanceService.Infrastructure.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CurrencyRates.FinanceService.Api.Controllers;

/// <summary>
/// Dev-only эндпоинт для получения JWT тестового пользователя без UserService.
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("api/finance/dev")]
public sealed class DevAuthController(
    DevTokenService tokenService,
    IOptions<SeedOptions> seedOptions,
    IHostEnvironment environment) : ControllerBase
{
    /// <summary>
    /// Выпускает JWT для seed-пользователя. Доступен только в среде Development.
    /// </summary>
    /// <returns>JWT и данные тестового пользователя или <c>404 Not Found</c> вне Development.</returns>
    [HttpPost("token")]
    [ProducesResponseType(typeof(DevTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<DevTokenResponse> CreateToken()
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        var seed = seedOptions.Value;
        var token = tokenService.CreateToken(seed.TestUserId, seed.TestUserName);
        return Ok(new DevTokenResponse(token, seed.TestUserId, seed.TestUserName));
    }

    /// <summary>
    /// Ответ dev-эндпоинта с JWT и идентификатором тестового пользователя.
    /// </summary>
    /// <param name="Token">JWT access token.</param>
    /// <param name="UserId">Идентификатор seed-пользователя.</param>
    /// <param name="UserName">Имя seed-пользователя.</param>
    public sealed record DevTokenResponse(string Token, Guid UserId, string UserName);
}
