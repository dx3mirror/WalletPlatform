namespace WalletPlatform.Shared.Contracts.Events;

/// <summary>
/// Базовый класс для интеграционных событий (для Outbox/Inbox).
/// Используется для межсервисного взаимодействия через message broker.
/// </summary>
public abstract record IntegrationEvent
{
    /// <summary>
    /// Уникальный идентификатор события.
    /// </summary>
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Время создания события (UTC).
    /// </summary>
    public DateTimeOffset OccurredAtUtc { get; init; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Correlation ID для трассировки.
    /// </summary>
    public string? CorrelationId { get; init; }

    /// <summary>
    /// Causation ID (ID события-причины).
    /// </summary>
    public string? CausationId { get; init; }

    /// <summary>
    /// Тип события (для routing).
    /// </summary>
    public virtual string EventType => GetType().Name;

    /// <summary>
    /// Имя топика Kafka (переопределить в наследниках, например identity.user.created).
    /// </summary>
    public abstract string TopicName { get; }
}

