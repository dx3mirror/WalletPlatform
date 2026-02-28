using MongoDB.Bson;
using MongoDB.Driver;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Repositories;

/// <summary>
/// Выполняет операции с коллекциями MongoDB через BsonDocument и FilterDefinition.
/// </summary>
public interface IMongoDirectRepository
{
    Task<BsonDocument?> FindOneAsync(
        string collectionName,
        FilterDefinition<BsonDocument> filter,
        ProjectionDefinition<BsonDocument>? projection,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<BsonDocument>> FindManyAsync(
        string collectionName,
        FilterDefinition<BsonDocument> filter,
        ProjectionDefinition<BsonDocument>? projection,
        int skip,
        int take,
        CancellationToken cancellationToken);

    Task<long> CountAsync(
        string collectionName,
        FilterDefinition<BsonDocument> filter,
        CancellationToken cancellationToken);

    Task<BulkWriteResult<BsonDocument>> BulkWriteAsync(
        string collectionName,
        IReadOnlyCollection<WriteModel<BsonDocument>> operations,
        bool isOrdered,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<BulkWriteResult<BsonDocument>>> BulkWriteBatchesDataflowAsync(
        string collectionName,
        IReadOnlyCollection<WriteModel<BsonDocument>> operations,
        int batchSize,
        int maxParallelism,
        bool isOrdered,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<BsonDocument>> FindByShardKeysParallelAsync(
        string collectionName,
        string shardKeyField,
        IReadOnlyCollection<BsonValue> shardKeys,
        FilterDefinition<BsonDocument>? baseFilter,
        ProjectionDefinition<BsonDocument>? projection,
        int maxParallelism,
        CancellationToken cancellationToken);
}
