using FluentValidation;
using MediatR;

namespace CurrencyRates.FinanceService.Application.Common.Behaviors;

/// <summary>
/// Pipeline-поведение MediatR: выполняет FluentValidation перед обработчиком команды или запроса.
/// </summary>
/// <typeparam name="TRequest">Тип запроса MediatR.</typeparam>
/// <typeparam name="TResponse">Тип ответа обработчика.</typeparam>
public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    /// <summary>
    /// Валидирует запрос и передаёт управление следующему обработчику pipeline.
    /// </summary>
    /// <param name="request">Входящий запрос.</param>
    /// <param name="next">Делегат следующего шага pipeline.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Результат обработчика после успешной валидации.</returns>
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);
        var validationResults = await Task.WhenAll(
            validators.Select(validator => validator.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .ToList();

        if (failures.Count != 0)
        {
            throw new ValidationException(failures);
        }

        return await next();
    }
}
