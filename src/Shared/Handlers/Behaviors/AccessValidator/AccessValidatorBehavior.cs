using MediatR;

namespace WalletPlatform.Shared.Handlers.Behaviors.AccessValidator;

/// <summary>
/// Поведение пайплайна: перед обработчиком вызывает все IAccessValidatorHandler для запроса.
/// </summary>
public class AccessValidatorBehavior<TRequest, TResponse>(
    IEnumerable<IAccessValidatorHandler<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull, IRequest<TResponse>
{
    /// <inheritdoc />
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var tasks = validators.Select(v => v.ValidateAsync(request, cancellationToken));
        await Task.WhenAll(tasks);
        return await next();
    }
}
