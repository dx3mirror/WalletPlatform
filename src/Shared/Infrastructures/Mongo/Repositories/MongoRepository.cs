using System.Linq.Expressions;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using WalletPlatform.Shared.Domain;
using WalletPlatform.Shared.Infrastructures.Mongo.Providers;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Repositories;

/// <summary>
/// Репозиторий для агрегатов на типизированной коллекции MongoDB.
/// </summary>
public sealed class MongoRepository<TAggregate> : IMongoRepository<TAggregate>
    where TAggregate : AggregateRoot
{
    private static readonly (string IdElement, string VersionElement) ElementNames = ResolveElementNames();
    private readonly IMongoCollection<TAggregate> _collection;

    public MongoRepository(IMongoCollectionProvider collectionProvider)
    {
        _collection = collectionProvider.GetCollection<TAggregate>();
    }

    /// <inheritdoc />
    public IQueryable<TAggregate> AsQueryable() => _collection.AsQueryable();

    /// <inheritdoc />
    public async Task<TAggregate?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _collection
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TAggregate>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        var cursor = await _collection
            .FindAsync(x => ids.Contains(x.Id), cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        return await cursor.ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TAggregate>> FindAsync(
        Expression<Func<TAggregate, bool>> predicate,
        int skip,
        int take,
        CancellationToken cancellationToken)
    {
        if (take <= 0)
        {
            return [];
        }

        var query = _collection.Find(predicate).Skip(Math.Max(skip, 0)).Limit(take);
        return await query.ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TProjection>> FindProjectedAsync<TProjection>(
        Expression<Func<TAggregate, bool>> predicate,
        Expression<Func<TAggregate, TProjection>> projection,
        int skip,
        int take,
        CancellationToken cancellationToken)
    {
        if (take <= 0)
        {
            return [];
        }

        var query = _collection.Find(predicate)
            .Project(projection)
            .Skip(Math.Max(skip, 0))
            .Limit(take);

        return await query.ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public Task<long> CountAsync(Expression<Func<TAggregate, bool>> predicate, CancellationToken cancellationToken)
        => _collection.CountDocumentsAsync(predicate, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task InsertAsync(TAggregate aggregate, CancellationToken cancellationToken)
        => _collection.InsertOneAsync(aggregate, cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task InsertManyAsync(
        IReadOnlyCollection<TAggregate> aggregates,
        bool isOrdered,
        CancellationToken cancellationToken)
    {
        if (aggregates.Count == 0)
        {
            return Task.CompletedTask;
        }

        return _collection.InsertManyAsync(
            aggregates,
            new InsertManyOptions { IsOrdered = isOrdered },
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<BulkWriteResult<TAggregate>> BulkWriteAsync(
        IReadOnlyCollection<WriteModel<TAggregate>> operations,
        bool isOrdered,
        CancellationToken cancellationToken)
    {
        if (operations.Count == 0)
        {
            throw new ArgumentException("Bulk operations collection must not be empty.", nameof(operations));
        }

        return _collection.BulkWriteAsync(
            operations,
            new BulkWriteOptions { IsOrdered = isOrdered },
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ReplaceAsync(TAggregate aggregate, CancellationToken cancellationToken)
    {
        long expectedVersion = aggregate.Version;

        // Условная замена по Id и текущей версии.
        // Версия в документе увеличивается на 1.
        string idElement = ElementNames.IdElement;
        string versionElement = ElementNames.VersionElement;

        BsonDocument replacement = aggregate.ToBsonDocument();
        replacement[versionElement] = expectedVersion + 1;

        var rawCollection = _collection.Database.GetCollection<BsonDocument>(_collection.CollectionNamespace.CollectionName);
        var filter = Builders<BsonDocument>.Filter.And(
            Builders<BsonDocument>.Filter.Eq(idElement, aggregate.Id),
            Builders<BsonDocument>.Filter.Eq(versionElement, expectedVersion));

        ReplaceOneResult result = await rawCollection
            .ReplaceOneAsync(filter, replacement, new ReplaceOptions { IsUpsert = false }, cancellationToken)
            .ConfigureAwait(false);

        if (result.ModifiedCount == 0)
        {
            return false;
        }

        aggregate.IncrementVersion();
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(Guid id, long? expectedVersion, CancellationToken cancellationToken)
    {
        FilterDefinition<TAggregate> filter = expectedVersion.HasValue
            ? Builders<TAggregate>.Filter.Where(x => x.Id == id && x.Version == expectedVersion.Value)
            : Builders<TAggregate>.Filter.Where(x => x.Id == id);

        DeleteResult result = await _collection.DeleteOneAsync(filter, cancellationToken).ConfigureAwait(false);
        return result.DeletedCount > 0;
    }

    private static (string IdElement, string VersionElement) ResolveElementNames()
    {
        var map = BsonClassMap.LookupClassMap(typeof(TAggregate));
        return (
            map.GetMemberMap(nameof(Entity.Id)).ElementName,
            map.GetMemberMap(nameof(AggregateRoot.Version)).ElementName
        );
    }
}
