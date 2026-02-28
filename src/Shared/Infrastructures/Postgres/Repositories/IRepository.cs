using System.Linq.Expressions;

namespace WalletPlatform.Shared.Infrastructures.Postgres.Repositories;

/// <summary>
/// Репозиторий для доступа к данным.
/// </summary>
/// <typeparam name="TEntity">Тип сущности.</typeparam>
public interface IRepository<TEntity> where TEntity : class
{
    /// <summary>
    /// Возвращает IQueryable для построения запросов.
    /// </summary>
    IQueryable<TEntity> AsQueryable();

    /// <summary>
    /// Возвращает IQueryable без трекинга (read-only, faster).
    /// </summary>
    IQueryable<TEntity> AsNoTracking();

    /// <summary>
    /// Добавляет сущность в хранилище.
    /// </summary>
    Task AddAsync(TEntity entity, CancellationToken cancellationToken);

    /// <summary>
    /// Добавляет сущности в хранилище (batch).
    /// </summary>
    Task AddRangeAsync(TEntity[] entities, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает отфильтрованный IQueryable.
    /// </summary>
    IQueryable<TEntity> Where(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Обновляет данные сущности.
    /// </summary>
    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken);

    /// <summary>
    /// Удаляет сущности.
    /// </summary>
    Task DeleteRangeAsync(TEntity[] entities, CancellationToken cancellationToken);

    /// <summary>
    /// Удаляет одну сущность.
    /// </summary>
    Task DeleteAsync(TEntity entity, CancellationToken cancellationToken);

    /// <summary>
    /// Находит сущность по первичному ключу.
    /// </summary>
    Task<TEntity?> FindAsync<TKey>(TKey id, CancellationToken cancellationToken) where TKey : notnull;

    /// <summary>
    /// Выполняет raw SQL.
    /// </summary>
    Task ExecuteRawSqlAsync(string sql, CancellationToken cancellationToken, params object[] parameters);

    /// <summary>
    /// Сохраняет изменения без автоматического SaveChanges (для batch операций).
    /// </summary>
    void Add(TEntity entity);

    /// <summary>
    /// Batch add без автоматического SaveChanges.
    /// </summary>
    void AddRange(TEntity[] entities);

    /// <summary>
    /// Явный SaveChanges (для batch операций).
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
