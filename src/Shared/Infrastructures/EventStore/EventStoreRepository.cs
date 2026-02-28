using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace WalletPlatform.Shared.Infrastructures.EventStore;

/// <summary>
/// Реализация IEventStoreRepository через EF Core.
/// </summary>
/// <typeparam name="TRow">Тип строки события.</typeparam>
/// <typeparam name="TContext">Тип DbContext.</typeparam>
public class EventStoreRepository<TRow, TContext> : IEventStoreRepository<TRow>
    where TRow : EventStoreRow
    where TContext : DbContext
{
    protected TContext Context { get; }
    protected DbSet<TRow> DbSet => Context.Set<TRow>();

    public EventStoreRepository(TContext context)
    {
        Context = context;
    }

    /// <inheritdoc/>
    public IQueryable<TRow> AsNoTracking() => DbSet.AsNoTracking();

    /// <inheritdoc/>
    public IQueryable<TRow> Where(Expression<Func<TRow, bool>> predicate) => DbSet.Where(predicate);

    /// <inheritdoc/>
    public async Task AddRangeAsync(TRow[] rows, CancellationToken cancellationToken)
    {
        DbSet.AddRange(rows);
        await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}

