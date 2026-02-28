using System.Runtime.CompilerServices;
using FluentValidation;
using MediatR;

namespace WalletPlatform.Shared.Handlers.Behaviors.DataValidator;

/// <summary>
/// Pipeline: валидация запроса через FluentValidation. Без аллокаций при отсутствии валидаторов.
/// </summary>
public class ValidationRequestBehavior<TRequest, TResult>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResult>
    where TRequest : notnull, IRequest<TResult>
{
    public async Task<TResult> Handle(TRequest request, RequestHandlerDelegate<TResult> next, CancellationToken cancellationToken)
    {
        // Fast path: нет валидаторов — сразу в handler.
        if (validators is IReadOnlyList<IValidator<TRequest>> list && list.Count == 0)
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        if (validators is IReadOnlyList<IValidator<TRequest>> roList)
        {
            if (roList.Count == 1)
            {
                var result = await roList[0].ValidateAsync(context, cancellationToken);
                if (!result.IsValid)
                {
                    ThrowValidationException(result.Errors);
                }
                return await next();
            }

            return await ValidateMany(roList, context, next, cancellationToken);
        }

        return await ValidateMany(validators, context, next, cancellationToken);
    }

    private static async Task<TResult> ValidateMany(
        IEnumerable<IValidator<TRequest>> validatorsEnumerable,
        ValidationContext<TRequest> context,
        RequestHandlerDelegate<TResult> next,
        CancellationToken cancellationToken)
    {
        List<FluentValidation.Results.ValidationFailure>? failures = null;

        foreach (var validator in validatorsEnumerable)
        {
            var result = await validator.ValidateAsync(context, cancellationToken);
            if (!result.IsValid)
            {
                failures ??= new List<FluentValidation.Results.ValidationFailure>(result.Errors.Count);
                foreach (var e in result.Errors)
                {
                    failures.Add(e);
                }
            }
        }

        if (failures is { Count: > 0 })
        {
            ThrowValidationException(failures);
        }

        return await next();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowValidationException(IEnumerable<FluentValidation.Results.ValidationFailure> errors)
    {
        var message = string.Join(Environment.NewLine,
            errors.Select(e => $"Поле '{e.PropertyName}': {e.ErrorMessage}"));
        throw new FluentValidation.ValidationException(message);
    }
}
