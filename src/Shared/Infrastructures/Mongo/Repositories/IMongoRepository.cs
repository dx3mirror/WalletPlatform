using System.Linq.Expressions;
using MongoDB.Driver;
using WalletPlatform.Shared.Domain;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Repositories;

/// <summary>
/// Mongo-репозиторий для доменных агрегатов.
/// </summary>
public interface IMongoRepository<TAggregate> where TAggregate : AggregateRoot
{
    IQueryable<TAggregate> AsQueryable();

    Task<TAggregate?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<TAggregate>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<TAggregate>> FindAsync(
        Expression<Func<TAggregate, bool>> predicate,
        int skip,
        int take,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<TProjection>> FindProjectedAsync<TProjection>(
        Expression<Func<TAggregate, bool>> predicate,
        Expression<Func<TAggregate, TProjection>> projection,
        int skip,
        int take,
        CancellationToken cancellationToken);

    Task<long> CountAsync(Expression<Func<TAggregate, bool>> predicate, CancellationToken cancellationToken);

    Task InsertAsync(TAggregate aggregate, CancellationToken cancellationToken);

    Task InsertManyAsync(
        IReadOnlyCollection<TAggregate> aggregates,
        bool isOrdered,
        CancellationToken cancellationToken);

    Task<BulkWriteResult<TAggregate>> BulkWriteAsync(
        IReadOnlyCollection<WriteModel<TAggregate>> operations,
        bool isOrdered,
        CancellationToken cancellationToken);

    /// <summary>
    /// Save с optimistic concurrency по полю Version.
    /// Возвращает false при конфликте версий.
    /// </summary>
    Task<bool> ReplaceAsync(TAggregate aggregate, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(Guid id, long? expectedVersion, CancellationToken cancellationToken);
}
