using MediatR;

namespace WalletPlatform.Shared.Handlers.Events;

/// <summary>
/// Обработчик интеграционного события (MediatR INotificationHandler).
/// </summary>
/// <typeparam name="TEvent">Тип события.</typeparam>
public interface IEventHandler<in TEvent> : INotificationHandler<TEvent>
    where TEvent : IEvent
{
}

