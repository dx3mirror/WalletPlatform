using MongoDB.Bson;
using MongoDB.Driver;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Repositories;

/// <summary>
/// Принимает операции записи и выполняет их batched flush в MongoDB.
/// </summary>
public interface IMongoWriteCoordinator
{
    ValueTask EnqueueAsync(
        string collectionName,
        WriteModel<BsonDocument> operation,
        CancellationToken cancellationToken = default);

    ValueTask EnqueueBatchAsync(
        string collectionName,
        IReadOnlyCollection<WriteModel<BsonDocument>> operations,
        CancellationToken cancellationToken = default);
}
