using CurrencyRates.FinanceService.Api.Auth;
using CurrencyRates.FinanceService.Infrastructure.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CurrencyRates.FinanceService.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/finance/dev")]
public sealed class DevAuthController(
    DevTokenService tokenService,
    IOptions<SeedOptions> seedOptions,
    IHostEnvironment environment) : ControllerBase
{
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

    public sealed record DevTokenResponse(string Token, Guid UserId, string UserName);
}
