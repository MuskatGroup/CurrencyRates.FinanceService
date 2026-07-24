using System.Net;
using System.Text.Json;
using CurrencyRates.FinanceService.Domain.Exceptions;
using FluentValidation;

namespace CurrencyRates.FinanceService.Api.Middleware;

/// <summary>
/// Перехватывает необработанные исключения и возвращает ответы в формате RFC 7807 Problem Details.
/// </summary>
public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    /// <summary>
    /// Выполняет следующий middleware и обрабатывает известные доменные и валидационные ошибки.
    /// </summary>
    /// <param name="context">Контекст текущего HTTP-запроса.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException exception)
        {
            logger.LogWarning(exception, "Validation failed");
            await WriteProblemAsync(
                context,
                HttpStatusCode.BadRequest,
                "Validation failed",
                exception.Errors.Select(error => error.ErrorMessage).ToArray());
        }
        catch (CurrencyNotFoundException exception)
        {
            logger.LogWarning(exception, "Currency not found");
            await WriteProblemAsync(context, HttpStatusCode.NotFound, exception.Message);
        }
        catch (InvalidUserClaimException exception)
        {
            logger.LogWarning(exception, "Invalid user claim");
            await WriteProblemAsync(context, HttpStatusCode.Unauthorized, exception.Message);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled exception");
            await WriteProblemAsync(
                context,
                HttpStatusCode.InternalServerError,
                "An unexpected error occurred.");
        }
    }

    private static async Task WriteProblemAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string title,
        IReadOnlyCollection<string>? errors = null)
    {
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var payload = new
        {
            title,
            status = (int)statusCode,
            errors
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}
