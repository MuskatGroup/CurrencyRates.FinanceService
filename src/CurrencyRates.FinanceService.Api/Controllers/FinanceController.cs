using CurrencyRates.FinanceService.Api.Extensions;
using CurrencyRates.FinanceService.Application.Favorites.AddFavorite;
using CurrencyRates.FinanceService.Application.Favorites.RemoveFavorite;
using CurrencyRates.FinanceService.Application.Rates.GetUserRates;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyRates.FinanceService.Api.Controllers;

/// <summary>
/// HTTP API курсов валют и управления избранным для авторизованного пользователя.
/// </summary>
[ApiController]
[Authorize]
[Route("api/finance")]
public sealed class FinanceController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Возвращает курсы валют из избранного текущего пользователя.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Список курсов избранных валют; пустой массив, если избранное пусто.</returns>
    [HttpGet("rates")]
    [ProducesResponseType(typeof(IReadOnlyList<CurrencyRateDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<CurrencyRateDto>>> GetRates(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var rates = await sender.Send(new GetUserRatesQuery(userId), cancellationToken);
        return Ok(rates);
    }

    /// <summary>
    /// Добавляет валюту в избранное текущего пользователя.
    /// </summary>
    /// <param name="currencyId">Код валюты (например, USD).</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns><c>204 No Content</c> при успешном добавлении или если валюта уже в избранном.</returns>
    [HttpPost("favorites/{currencyId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddFavorite(string currencyId, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        await sender.Send(new AddFavoriteCommand(userId, currencyId), cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Удаляет валюту из избранного текущего пользователя.
    /// </summary>
    /// <param name="currencyId">Код валюты (например, USD).</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns><c>204 No Content</c> при успешном удалении или если записи не было.</returns>
    [HttpDelete("favorites/{currencyId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RemoveFavorite(string currencyId, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        await sender.Send(new RemoveFavoriteCommand(userId, currencyId), cancellationToken);
        return NoContent();
    }
}
