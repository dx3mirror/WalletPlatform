using MediatR;
using Microsoft.Extensions.Logging;
using WalletPlatform.Shared.Handlers.Events;
using WalletPlatform.Shared.Handlers.Internal;

namespace WalletPlatform.Shared.Handlers.Behaviors.Events;

/// <summary>
/// Pipeline: после выполнения команды дренирует очередь событий и публикует их через MediatR.
/// </summary>
public class EventSendingBehavior<TRequest, TResult>(
    IEventMessageProvider eventMessageProvider,
    IMediator mediator,
    ILogger<EventSendingBehavior<TRequest, TResult>> logger)
    : IPipelineBehavior<TRequest, TResult>
    where TRequest : notnull, IRequest<TResult>
{
    public async Task<TResult> Handle(TRequest request, RequestHandlerDelegate<TResult> next, CancellationToken cancellationToken)
    {
        var result = await next();

        if (!RequestTypeCache.IsCommand(request.GetType()))
        {
            return result;
        }

        try
        {
            while (eventMessageProvider.Get() is { } @event)
            {
                await mediator.Publish(@event, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Event dispatch failed after command {RequestType}", typeof(TRequest).Name);
            throw new InvalidOperationException("Event dispatch failed after command.", ex);
        }

        return result;
    }
}
