using MediatR;

namespace WalletPlatform.Shared.Handlers.Events;

/// <summary>
/// Интеграционное событие (для межсервисного взаимодействия, MediatR INotification).
/// </summary>
public interface IEvent : INotification
{
    /// <summary>
    /// Уникальный идентификатор события.
    /// </summary>
    Guid EventId { get; }

    /// <summary>
    /// Время возникновения события.
    /// </summary>
    DateTimeOffset OccurredAtUtc { get; }

    /// <summary>
    /// Correlation ID цепочки запроса (трассировка).
    /// </summary>
    string? CorrelationId { get; }
}

/// <summary>
/// Базовая реализация интеграционного события.
/// </summary>
public abstract record EventBase : IEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTimeOffset OccurredAtUtc { get; init; } = DateTimeOffset.UtcNow;
    public string? CorrelationId { get; init; }
}

