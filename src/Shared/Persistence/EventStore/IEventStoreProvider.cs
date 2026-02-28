using WalletPlatform.Shared.Infrastructures.EventStore;

namespace WalletPlatform.Shared.Persistence.EventStore;

/// <summary>
/// Провайдер EventStore (стримы событий).
/// </summary>
public interface IEventStoreProvider<TRow> where TRow : EventStoreRow
{
    /// <summary>
    /// Читает стрим по версии. fromVersion -1 = с начала.
    /// </summary>
    Task<IReadOnlyList<TRow>> ReadStreamAsync(
        Guid aggregateId,
        CancellationToken cancellationToken,
        int fromVersion = -1);

    /// <summary>
    /// Читает стрим до версии toVersion.
    /// </summary>
    Task<IReadOnlyList<TRow>> ReadStreamToVersionAsync(
        Guid aggregateId,
        int toVersion,
        CancellationToken cancellationToken);

    /// <summary>
    /// Добавляет события. Оптимистичная блокировка по expectedVersion.
    /// </summary>
    Task<IReadOnlyList<TRow>> AppendAsync(
        Guid aggregateId,
        int expectedVersion,
        IEnumerable<EventData> events,
        CancellationToken cancellationToken);

    /// <summary>
    /// Проверяет существование стрима.
    /// </summary>
    Task<bool> StreamExistsAsync(
        Guid aggregateId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Текущая версия стрима (-1 если нет).
    /// </summary>
    Task<int> GetStreamVersionAsync(
        Guid aggregateId,
        CancellationToken cancellationToken);
}

/// <summary>
/// Данные события для записи в стрим.
/// </summary>
public readonly record struct EventData(
    Guid EventId,
    string Type,
    string Payload,
    string? Metadata = null);

