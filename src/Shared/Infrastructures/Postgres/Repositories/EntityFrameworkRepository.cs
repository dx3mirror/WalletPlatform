using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;

namespace WalletPlatform.Shared.Infrastructures.Postgres.Repositories;

/// <summary>
/// EF Core репозиторий.
/// </summary>
public sealed class EntityFrameworkRepository<TEntity> : IRepository<TEntity>
    where TEntity : class
{
    private readonly DbContext _dbContext;
    private readonly DbSet<TEntity> _dbSet;

    public EntityFrameworkRepository(DbContext context)
    {
        _dbContext = context;
        _dbSet = context.Set<TEntity>();
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IQueryable<TEntity> AsQueryable() => _dbSet;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IQueryable<TEntity> AsNoTracking() => _dbSet.AsNoTracking();

    /// <inheritdoc/>
    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken)
    {
        _dbSet.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task AddRangeAsync(TEntity[] entities, CancellationToken cancellationToken)
    {
        if (entities.Length == 0) return;

        _dbSet.AddRange(entities);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IQueryable<TEntity> Where(Expression<Func<TEntity, bool>> predicate) => _dbSet.Where(predicate);

    /// <inheritdoc/>
    public async Task UpdateAsync(TEntity entity, CancellationToken cancellationToken)
    {
        var entry = _dbContext.Entry(entity);
        if (entry.State == EntityState.Detached)
        {
            _dbSet.Attach(entity);
        }
        entry.State = EntityState.Modified;

        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task DeleteRangeAsync(TEntity[] entities, CancellationToken cancellationToken)
    {
        if (entities.Length == 0) return;

        _dbSet.RemoveRange(entities);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(TEntity entity, CancellationToken cancellationToken)
    {
        _dbSet.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<TEntity?> FindAsync<TKey>(TKey id, CancellationToken cancellationToken) where TKey : notnull
    {
        return await _dbSet.FindAsync([id], cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task ExecuteRawSqlAsync(string sql, CancellationToken cancellationToken, params object[] parameters)
    {
        await _dbContext.Database.ExecuteSqlRawAsync(sql, parameters, cancellationToken);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(TEntity entity) => _dbSet.Add(entity);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddRange(TEntity[] entities) => _dbSet.AddRange(entities);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        => _dbContext.SaveChangesAsync(cancellationToken);
}
