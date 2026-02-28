namespace WalletPlatform.Shared.Infrastructures.Outbox;

/// <summary>
/// Репозиторий для работы с Outbox.
/// </summary>
public interface IOutboxRepository
{
    /// <summary>
    /// Добавляет сообщения в outbox (в рамках текущей транзакции).
    /// </summary>
    Task Add(OutboxMessage message, CancellationToken cancellationToken);

    /// <summary>
    /// Добавляет несколько сообщений в outbox.
    /// </summary>
    Task AddRange(IEnumerable<OutboxMessage> messages, CancellationToken cancellationToken);

    /// <summary>
    /// Получает необработанные сообщения для публикации.
    /// </summary>
    Task<IReadOnlyList<OutboxMessage>> GetUnprocessedAsync(
        int batchSize,
        CancellationToken cancellationToken);

    /// <summary>
    /// Помечает сообщение как обработанное.
    /// </summary>
    Task MarkAsProcessedAsync(
        Guid messageId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Помечает сообщение как ошибочное.
    /// </summary>
    Task MarkAsFailedAsync(
        Guid messageId,
        string error,
        DateTimeOffset? nextRetryAt,
        CancellationToken cancellationToken);
}

