namespace WalletPlatform.Shared.Infrastructures.Outbox;

/// <summary>
/// Сообщение в Inbox для идемпотентной обработки.
/// Inbox Pattern для предотвращения дублирования.
/// </summary>
public class InboxMessage
{
    /// <summary>
    /// Уникальный идентификатор сообщения (из Outbox источника).
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Тип события.
    /// </summary>
    public string Type { get; set; } = null!;

    /// <summary>
    /// Сериализованный payload (JSON).
    /// </summary>
    public string Payload { get; set; } = null!;

    /// <summary>
    /// Время получения сообщения.
    /// </summary>
    public DateTimeOffset ReceivedAtUtc { get; set; }

    /// <summary>
    /// Время обработки.
    /// </summary>
    public DateTimeOffset? ProcessedAtUtc { get; set; }

    /// <summary>
    /// Ошибка при обработке (если была).
    /// </summary>
    public string? Error { get; set; }

    /// <summary>
    /// Consumer, обработавший сообщение.
    /// </summary>
    public string? ConsumerName { get; set; }
}

