using Microsoft.AspNetCore.Mvc;

namespace CurrencyRates.FinanceService.Api.Controllers;

/// <summary>
/// Проверка доступности сервиса FinanceService.
/// </summary>
[ApiController]
[Route("[controller]")]
public sealed class HealthCheckController : ControllerBase
{
    /// <summary>
    /// Возвращает успешный статус, если сервис доступен.
    /// </summary>
    /// <returns><c>200 OK</c> без тела ответа.</returns>
    [HttpGet("health")]
    public ActionResult CheckHealth()
    {
        return Ok();
    }
}
