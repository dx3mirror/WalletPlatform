using Microsoft.EntityFrameworkCore;
using WalletPlatform.Shared.Infrastructures.EventStore;

namespace WalletPlatform.Shared.Persistence.EventStore;

/// <summary>
/// Реализация EventStore провайдера.
/// </summary>
public class EventStoreProvider<TRow> : IEventStoreProvider<TRow>
    where TRow : EventStoreRow, new()
{
    protected IEventStoreRepository<TRow> Repository { get; }

    public EventStoreProvider(IEventStoreRepository<TRow> repository)
    {
        Repository = repository;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TRow>> ReadStreamAsync(
        Guid aggregateId,
        CancellationToken cancellationToken,
        int fromVersion = -1)
    {
        return await Repository
            .AsNoTracking()
            .Where(x => x.AggregateId == aggregateId && x.Version > fromVersion)
            .OrderBy(x => x.Version)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TRow>> ReadStreamToVersionAsync(
        Guid aggregateId,
        int toVersion,
        CancellationToken cancellationToken)
    {
        return await Repository
            .AsNoTracking()
            .Where(x => x.AggregateId == aggregateId && x.Version <= toVersion)
            .OrderBy(x => x.Version)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TRow>> AppendAsync(
        Guid aggregateId,
        int expectedVersion,
        IEnumerable<EventData> events,
        CancellationToken cancellationToken)
    {
        // 1) Проверка оптимистичной блокировки
        var currentVersion = await GetStreamVersionAsync(aggregateId, cancellationToken)
            .ConfigureAwait(false);

        if (currentVersion != expectedVersion)
        {
            throw new ConcurrencyException(aggregateId, expectedVersion, currentVersion);
        }

        // 2) Подготовка событий
        var now = DateTimeOffset.UtcNow;
        var version = currentVersion;
        var rows = new List<TRow>(4);

        foreach (var evt in events)
        {
            version++;
            var row = CreateRow(aggregateId, version, evt, now);
            rows.Add(row);
        }

        if (rows.Count == 0)
            return [];

        // 3) Batch insert
        await Repository.AddRangeAsync([.. rows], cancellationToken).ConfigureAwait(false);

        return rows;
    }

    /// <inheritdoc/>
    public async Task<bool> StreamExistsAsync(
        Guid aggregateId,
        CancellationToken cancellationToken)
    {
        return await Repository
            .AsNoTracking()
            .AnyAsync(x => x.AggregateId == aggregateId, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<int> GetStreamVersionAsync(
        Guid aggregateId,
        CancellationToken cancellationToken)
    {
        return await Repository
            .Where(x => x.AggregateId == aggregateId)
            .MaxAsync(x => (int?)x.Version, cancellationToken)
            .ConfigureAwait(false) ?? -1;
    }

    /// <summary>
    /// Создаёт строку события.
    /// </summary>
    protected virtual TRow CreateRow(Guid aggregateId, int version, EventData evt, DateTimeOffset createdAt)
    {
        return new TRow
        {
            AggregateId = aggregateId,
            Version = version,
            EventId = evt.EventId,
            Type = evt.Type,
            Payload = evt.Payload,
            Metadata = evt.Metadata ?? "{}",
            CreatedAtUtc = createdAt
        };
    }
}

