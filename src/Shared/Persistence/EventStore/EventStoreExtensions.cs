using WalletPlatform.Shared.Infrastructures.EventStore;

namespace WalletPlatform.Shared.Persistence.EventStore;

/// <summary>
/// Расширения для EventStore (чтение/запись событий).
/// </summary>
public static class EventStoreExtensions
{
    /// <summary>
    /// Читает стрим и десериализует в события.
    /// </summary>
    public static async Task<IReadOnlyList<TEvent>> ReadEventsAsync<TRow, TEvent>(
        this IEventStoreProvider<TRow> provider,
        IEventSerializer<TEvent> serializer,
        Guid aggregateId,
        CancellationToken cancellationToken,
        int fromVersion = -1)
        where TRow : EventStoreRow
        where TEvent : class
    {
        var rows = await provider.ReadStreamAsync(aggregateId, cancellationToken, fromVersion)
            .ConfigureAwait(false);

        if (rows.Count == 0)
            return [];

        var events = new TEvent[rows.Count];
        for (var i = 0; i < rows.Count; i++)
        {
            events[i] = serializer.Deserialize(rows[i]);
        }

        return events;
    }

    /// <summary>
    /// Записывает события в стрим.
    /// </summary>
    public static async Task<int> AppendEventsAsync<TRow, TEvent>(
        this IEventStoreProvider<TRow> provider,
        IEventSerializer<TEvent> serializer,
        Guid aggregateId,
        int expectedVersion,
        IEnumerable<TEvent> events,
        CancellationToken cancellationToken)
        where TRow : EventStoreRow
        where TEvent : class
    {
        var eventData = events.Select(serializer.Serialize);
        var rows = await provider.AppendAsync(aggregateId, expectedVersion, eventData, cancellationToken)
            .ConfigureAwait(false);
        return rows.Count;
    }

    /// <summary>
    /// Записывает одно событие в стрим.
    /// </summary>
    public static Task<int> AppendEventAsync<TRow, TEvent>(
        this IEventStoreProvider<TRow> provider,
        IEventSerializer<TEvent> serializer,
        Guid aggregateId,
        int expectedVersion,
        TEvent @event,
        CancellationToken cancellationToken)
        where TRow : EventStoreRow
        where TEvent : class
    {
        return provider.AppendEventsAsync(serializer, aggregateId, expectedVersion, [@event], cancellationToken);
    }
}

