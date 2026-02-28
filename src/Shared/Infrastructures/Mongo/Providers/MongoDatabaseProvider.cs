using Microsoft.Extensions.Options;
using MongoDB.Driver;
using WalletPlatform.Shared.Infrastructures.Mongo.Options;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Providers;

internal sealed class MongoDatabaseProvider : IMongoDatabaseProvider
{
    public IMongoDatabase Database { get; }

    public MongoDatabaseProvider(IMongoClient client, IOptions<MongoOptions> options)
    {
        string databaseName = options.Value.DatabaseName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(databaseName))
        {
            throw new InvalidOperationException("Mongo:DatabaseName must be configured.");
        }

        Database = client.GetDatabase(databaseName);
    }
}
