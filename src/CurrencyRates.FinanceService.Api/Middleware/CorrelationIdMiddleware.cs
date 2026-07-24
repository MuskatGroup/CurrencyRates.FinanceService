using Serilog.Context;

namespace CurrencyRates.FinanceService.Api.Middleware;

/// <summary>
/// Обеспечивает сквозной идентификатор запроса <c>X-Correlation-Id</c> для поддержки и Seq.
/// </summary>
public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    /// <summary>Имя HTTP-заголовка correlation id.</summary>
    public const string HeaderName = "X-Correlation-Id";

    /// <summary>
    /// Читает или генерирует correlation id, кладёт в LogContext и response header.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers[HeaderName].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(correlationId))
        {
            correlationId = Guid.NewGuid().ToString("N");
        }

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context);
        }
    }
}
