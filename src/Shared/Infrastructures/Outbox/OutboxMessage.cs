namespace WalletPlatform.Shared.Infrastructures.Outbox;

/// <summary>
/// Сообщение в Outbox для гарантированной доставки.
/// Transactional Outbox Pattern.
/// </summary>
public class OutboxMessage
{
    /// <summary>
    /// Уникальный идентификатор сообщения.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Тип события (полное имя типа или routing key).
    /// </summary>
    public string Type { get; set; } = null!;

    /// <summary>
    /// Агрегат, породивший событие (для партиционирования).
    /// </summary>
    public Guid AggregateId { get; set; }

    /// <summary>
    /// Тип агрегата.
    /// </summary>
    public string AggregateType { get; set; } = null!;

    /// <summary>
    /// Сериализованный payload (JSON).
    /// </summary>
    public string Payload { get; set; } = null!;

    /// <summary>
    /// Correlation ID для трассировки.
    /// </summary>
    public string? CorrelationId { get; set; }

    /// <summary>
    /// Causation ID (ID события-причины).
    /// </summary>
    public string? CausationId { get; set; }

    /// <summary>
    /// Время создания события.
    /// </summary>
    public DateTimeOffset OccurredAtUtc { get; set; }

    /// <summary>
    /// Время добавления в outbox.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; set; }

    /// <summary>
    /// Время обработки (null = не обработано).
    /// </summary>
    public DateTimeOffset? ProcessedAtUtc { get; set; }

    /// <summary>
    /// Ошибка при обработке (если была).
    /// </summary>
    public string? Error { get; set; }

    /// <summary>
    /// Количество попыток обработки.
    /// </summary>
    public int RetryCount { get; set; }

    /// <summary>
    /// Следующая попытка обработки.
    /// </summary>
    public DateTimeOffset? NextRetryAtUtc { get; set; }
}

