using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using WalletPlatform.Shared.Infrastructures.Mongo.Migrations.Documents;
using WalletPlatform.Shared.Infrastructures.Mongo.Options;
using WalletPlatform.Shared.Infrastructures.Mongo.Providers;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Migrations;

internal sealed class MongoMigrationRunner : IMongoMigrationRunner
{
    private const string GlobalLockId = "global";

    private readonly IMongoDatabaseProvider _databaseProvider;
    private readonly IReadOnlyList<IMongoMigration> _migrations;
    private readonly MongoMigrationOptions _options;
    private readonly ILogger<MongoMigrationRunner> _logger;

    public MongoMigrationRunner(
        IMongoDatabaseProvider databaseProvider,
        IEnumerable<IMongoMigration> migrations,
        IOptions<MongoOptions> options,
        ILogger<MongoMigrationRunner> logger)
    {
        _databaseProvider = databaseProvider;
        _migrations = migrations
            .OrderBy(x => x.Id, StringComparer.Ordinal)
            .ToArray();
        _options = options.Value.Migrations;
        _logger = logger;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        if (!_options.Enabled || _migrations.Count == 0)
        {
            return;
        }

        var database = _databaseProvider.Database;
        var migrationCollection = database.GetCollection<MongoMigrationState>(_options.MigrationsCollectionName);
        var lockCollection = database.GetCollection<MongoMigrationLockState>(_options.LockCollectionName);
        string ownerId = Guid.NewGuid().ToString("N");

        bool lockAcquired = await TryAcquireLockAsync(lockCollection, ownerId, cancellationToken).ConfigureAwait(false);
        if (!lockAcquired)
        {
            _logger.LogInformation("Mongo migration lock is already held by another instance.");
            return;
        }

        try
        {
            var appliedIds = await migrationCollection
                .Find(Builders<MongoMigrationState>.Filter.Empty)
                .Project(x => x.Id)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            var applied = appliedIds.ToHashSet(StringComparer.Ordinal);

            foreach (var migration in _migrations)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (applied.Contains(migration.Id))
                {
                    continue;
                }

                _logger.LogInformation("Applying Mongo migration {MigrationId}.", migration.Id);
                await migration.UpAsync(database, cancellationToken).ConfigureAwait(false);

                await migrationCollection.InsertOneAsync(
                    new MongoMigrationState
                    {
                        Id = migration.Id,
                        AppliedAtUtc = DateTime.UtcNow
                    },
                    cancellationToken: cancellationToken).ConfigureAwait(false);

                _logger.LogInformation("Mongo migration {MigrationId} applied.", migration.Id);
            }
        }
        finally
        {
            await ReleaseLockAsync(lockCollection, ownerId, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<bool> TryAcquireLockAsync(
        IMongoCollection<MongoMigrationLockState> lockCollection,
        string ownerId,
        CancellationToken cancellationToken)
    {
        DateTime now = DateTime.UtcNow;
        DateTime expiresAt = now.AddSeconds(_options.LockTtlSeconds);

        var filter = Builders<MongoMigrationLockState>.Filter.And(
            Builders<MongoMigrationLockState>.Filter.Eq(x => x.Id, GlobalLockId),
            Builders<MongoMigrationLockState>.Filter.Or(
                Builders<MongoMigrationLockState>.Filter.Lte(x => x.ExpiresAtUtc, now),
                Builders<MongoMigrationLockState>.Filter.Eq(x => x.OwnerId, ownerId)));

        var update = Builders<MongoMigrationLockState>.Update
            .SetOnInsert(x => x.Id, GlobalLockId)
            .Set(x => x.OwnerId, ownerId)
            .Set(x => x.ExpiresAtUtc, expiresAt)
            .Set(x => x.UpdatedAtUtc, now);

        var result = await lockCollection.FindOneAndUpdateAsync(
            filter,
            update,
            new FindOneAndUpdateOptions<MongoMigrationLockState>
            {
                IsUpsert = true,
                ReturnDocument = ReturnDocument.After
            },
            cancellationToken).ConfigureAwait(false);

        return result is not null && string.Equals(result.OwnerId, ownerId, StringComparison.Ordinal);
    }

    private static async Task ReleaseLockAsync(
        IMongoCollection<MongoMigrationLockState> lockCollection,
        string ownerId,
        CancellationToken cancellationToken)
    {
        var filter = Builders<MongoMigrationLockState>.Filter.And(
            Builders<MongoMigrationLockState>.Filter.Eq(x => x.Id, GlobalLockId),
            Builders<MongoMigrationLockState>.Filter.Eq(x => x.OwnerId, ownerId));

        await lockCollection.DeleteOneAsync(filter, cancellationToken).ConfigureAwait(false);
    }
}
