namespace WalletPlatform.Shared.Domain.Events;

/// <summary>
/// Базовый доменный event для event-sourcing.
/// Содержит MessageId для трассировки/идемпотентности/аудита.
/// </summary>
public abstract record DomainEvent : IDomainEvent
{
    /// <summary>
    /// Идентификатор сообщения (event instance).
    /// Генерируется при создании события, но может быть восстановлен при десериализации из EventStore.
    /// </summary>
    public Guid MessageId { get; init; } = Guid.NewGuid();
}


