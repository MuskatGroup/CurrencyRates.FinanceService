using Microsoft.AspNetCore.Mvc;

namespace CurrencyRates.FinanceService.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HealthCheckController : ControllerBase
    {
        [HttpGet("health")]
        public ActionResult CheckHealth()
        {
            return Ok();
        }
    }
}
