using System.Linq.Expressions;

namespace WalletPlatform.Shared.Infrastructures.EventStore;

/// <summary>
/// Репозиторий для EventStore (работает с EF Core entity).
/// </summary>
/// <typeparam name="TRow">Тип строки события.</typeparam>
public interface IEventStoreRepository<TRow> where TRow : EventStoreRow
{
    /// <summary>
    /// Queryable без трекинга (read-only).
    /// </summary>
    IQueryable<TRow> AsNoTracking();

    /// <summary>
    /// Фильтрованный Queryable.
    /// </summary>
    IQueryable<TRow> Where(Expression<Func<TRow, bool>> predicate);

    /// <summary>
    /// Добавляет события (batch).
    /// </summary>
    Task AddRangeAsync(TRow[] rows, CancellationToken cancellationToken);
}
