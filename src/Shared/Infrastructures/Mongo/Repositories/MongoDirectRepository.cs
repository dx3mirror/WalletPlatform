using System.Collections.Concurrent;
using System.Threading.Tasks.Dataflow;
using MongoDB.Bson;
using MongoDB.Driver;
using WalletPlatform.Shared.Infrastructures.Mongo.Providers;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Repositories;

/// <summary>
/// Выполняет операции через MongoDB.Driver без LINQ-провайдера.
/// </summary>
public sealed class MongoDirectRepository : IMongoDirectRepository
{
    private readonly IMongoDatabaseProvider _databaseProvider;

    public MongoDirectRepository(IMongoDatabaseProvider databaseProvider)
    {
        _databaseProvider = databaseProvider;
    }

    public async Task<BsonDocument?> FindOneAsync(
        string collectionName,
        FilterDefinition<BsonDocument> filter,
        ProjectionDefinition<BsonDocument>? projection,
        CancellationToken cancellationToken)
    {
        var collection = GetCollection(collectionName);

        var options = new FindOptions<BsonDocument>
        {
            Projection = projection
        };

        using var cursor = await collection
            .FindAsync(filter, options, cancellationToken)
            .ConfigureAwait(false);

        return await cursor.FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<BsonDocument>> FindManyAsync(
        string collectionName,
        FilterDefinition<BsonDocument> filter,
        ProjectionDefinition<BsonDocument>? projection,
        int skip,
        int take,
        CancellationToken cancellationToken)
    {
        if (take <= 0)
        {
            return [];
        }

        var collection = GetCollection(collectionName);

        var options = new FindOptions<BsonDocument>
        {
            Projection = projection,
            Skip = Math.Max(skip, 0),
            Limit = take
        };

        using var cursor = await collection
            .FindAsync(filter, options, cancellationToken)
            .ConfigureAwait(false);

        return await cursor.ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    public Task<long> CountAsync(
        string collectionName,
        FilterDefinition<BsonDocument> filter,
        CancellationToken cancellationToken)
    {
        var collection = GetCollection(collectionName);
        return collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
    }

    public Task<BulkWriteResult<BsonDocument>> BulkWriteAsync(
        string collectionName,
        IReadOnlyCollection<WriteModel<BsonDocument>> operations,
        bool isOrdered,
        CancellationToken cancellationToken)
    {
        if (operations.Count == 0)
        {
            throw new ArgumentException("Bulk operations collection must not be empty.", nameof(operations));
        }

        var collection = GetCollection(collectionName);
        return collection.BulkWriteAsync(
            operations,
            new BulkWriteOptions { IsOrdered = isOrdered },
            cancellationToken);
    }

    public async Task<IReadOnlyList<BulkWriteResult<BsonDocument>>> BulkWriteBatchesDataflowAsync(
        string collectionName,
        IReadOnlyCollection<WriteModel<BsonDocument>> operations,
        int batchSize,
        int maxParallelism,
        bool isOrdered,
        CancellationToken cancellationToken)
    {
        if (operations.Count == 0)
        {
            return [];
        }

        if (batchSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(batchSize), "Batch size must be greater than zero.");
        }

        if (maxParallelism <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxParallelism), "Max parallelism must be greater than zero.");
        }

        var collection = GetCollection(collectionName);
        var results = new ConcurrentBag<BulkWriteResult<BsonDocument>>();

        var bufferBlock = new BufferBlock<WriteModel<BsonDocument>>(
            new DataflowBlockOptions
            {
                CancellationToken = cancellationToken,
                BoundedCapacity = Math.Max(batchSize * maxParallelism, batchSize)
            });

        var batchBlock = new BatchBlock<WriteModel<BsonDocument>>(
            batchSize,
            new GroupingDataflowBlockOptions
            {
                CancellationToken = cancellationToken,
                BoundedCapacity = Math.Max(maxParallelism * 2, 2)
            });

        var writeBlock = new ActionBlock<WriteModel<BsonDocument>[]>(
            async batch =>
            {
                var result = await collection
                    .BulkWriteAsync(
                        batch,
                        new BulkWriteOptions { IsOrdered = isOrdered },
                        cancellationToken)
                    .ConfigureAwait(false);

                results.Add(result);
            },
            new ExecutionDataflowBlockOptions
            {
                CancellationToken = cancellationToken,
                MaxDegreeOfParallelism = maxParallelism,
                BoundedCapacity = Math.Max(maxParallelism * 2, 2)
            });

        bufferBlock.LinkTo(batchBlock, new DataflowLinkOptions { PropagateCompletion = true });
        batchBlock.LinkTo(writeBlock, new DataflowLinkOptions { PropagateCompletion = true });

        foreach (var operation in operations)
        {
            await bufferBlock.SendAsync(operation, cancellationToken).ConfigureAwait(false);
        }

        batchBlock.TriggerBatch();
        bufferBlock.Complete();
        await writeBlock.Completion.ConfigureAwait(false);

        return results.ToArray();
    }

    public async Task<IReadOnlyList<BsonDocument>> FindByShardKeysParallelAsync(
        string collectionName,
        string shardKeyField,
        IReadOnlyCollection<BsonValue> shardKeys,
        FilterDefinition<BsonDocument>? baseFilter,
        ProjectionDefinition<BsonDocument>? projection,
        int maxParallelism,
        CancellationToken cancellationToken)
    {
        if (shardKeys.Count == 0)
        {
            return [];
        }

        if (maxParallelism <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxParallelism), "Max parallelism must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(shardKeyField))
        {
            throw new ArgumentException("Shard key field must not be empty.", nameof(shardKeyField));
        }

        var collection = GetCollection(collectionName);
        var bag = new ConcurrentBag<BsonDocument>();
        var semaphore = new SemaphoreSlim(maxParallelism, maxParallelism);

        try
        {
            var tasks = shardKeys.Select(async shardKeyValue =>
            {
                await semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
                try
                {
                    var shardFilter = Builders<BsonDocument>.Filter.Eq(shardKeyField, shardKeyValue);
                    var filter = baseFilter is null
                        ? shardFilter
                        : Builders<BsonDocument>.Filter.And(baseFilter, shardFilter);

                    var options = new FindOptions<BsonDocument>
                    {
                        Projection = projection
                    };

                    using var cursor = await collection
                        .FindAsync(filter, options, cancellationToken)
                        .ConfigureAwait(false);

                    var documents = await cursor.ToListAsync(cancellationToken).ConfigureAwait(false);
                    foreach (var document in documents)
                    {
                        bag.Add(document);
                    }
                }
                finally
                {
                    semaphore.Release();
                }
            });

            await Task.WhenAll(tasks).ConfigureAwait(false);
        }
        finally
        {
            semaphore.Dispose();
        }

        return bag.ToArray();
    }

    private IMongoCollection<BsonDocument> GetCollection(string collectionName)
    {
        if (string.IsNullOrWhiteSpace(collectionName))
        {
            throw new ArgumentException("Collection name must not be empty.", nameof(collectionName));
        }

        return _databaseProvider.Database.GetCollection<BsonDocument>(collectionName.Trim());
    }
}
