using MongoDB.Driver;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Providers;

/// <summary>
/// Даёт доступ к целевой Mongo-базе.
/// </summary>
public interface IMongoDatabaseProvider
{
    IMongoDatabase Database { get; }
}
