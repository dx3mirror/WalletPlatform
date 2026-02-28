using MongoDB.Driver;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Providers;

/// <summary>
/// Возвращает типизированные Mongo-коллекции.
/// </summary>
public interface IMongoCollectionProvider
{
    IMongoCollection<TDocument> GetCollection<TDocument>();
}
