namespace WalletPlatform.Shared.Infrastructures.Outbox;

/// <summary>
/// Репозиторий для работы с Inbox.
/// </summary>
public interface IInboxRepository
{
    /// <summary>
    /// Проверяет, было ли сообщение уже обработано.
    /// </summary>
    Task<bool> ExistsAsync(Guid messageId, CancellationToken cancellationToken);

    /// <summary>
    /// Добавляет сообщение в inbox.
    /// </summary>
    Task AddAsync(InboxMessage message, CancellationToken cancellationToken);

    /// <summary>
    /// Помечает сообщение как обработанное.
    /// </summary>
    Task MarkAsProcessedAsync(
        Guid messageId,
        string consumerName,
        CancellationToken cancellationToken);

    /// <summary>
    /// Помечает сообщение как ошибочное.
    /// </summary>
    Task MarkAsFailedAsync(
        Guid messageId,
        string error,
        CancellationToken cancellationToken);
}

