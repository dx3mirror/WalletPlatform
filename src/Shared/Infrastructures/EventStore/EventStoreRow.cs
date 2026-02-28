namespace WalletPlatform.Shared.Infrastructures.EventStore;

/// <summary>
/// Базовая строка события в EventStore (EF Core entity).
/// Наследуй для конкретных таблиц (LedgerEventStore, WalletEventStore).
/// </summary>
public abstract class EventStoreRow
{
    /// <summary>
    /// Id агрегата (stream id).
    /// </summary>
    public Guid AggregateId { get; set; }

    /// <summary>
    /// Версия события в стриме (0, 1, 2, ...).
    /// </summary>
    public int Version { get; set; }

    /// <summary>
    /// Тип события (discriminator).
    /// </summary>
    public string Type { get; set; } = null!;

    /// <summary>
    /// JSON payload события.
    /// </summary>
    public string Payload { get; set; } = null!;

    /// <summary>
    /// JSON метаданные (correlation, causation, user, etc).
    /// </summary>
    public string Metadata { get; set; } = "{}";

    /// <summary>
    /// Уникальный id события (idempotency key).
    /// </summary>
    public Guid EventId { get; set; }

    /// <summary>
    /// Время записи события.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; set; }
}
