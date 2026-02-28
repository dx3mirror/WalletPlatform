using System.Collections.Concurrent;
using MongoDB.Driver;
using WalletPlatform.Shared.Infrastructures.Mongo.Configuration;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Providers;

internal sealed class MongoCollectionProvider : IMongoCollectionProvider
{
    private readonly IMongoDatabaseProvider _databaseProvider;
    private readonly IMongoCollectionNameResolver _collectionNameResolver;
    private readonly ConcurrentDictionary<Type, object> _collections = new();

    public MongoCollectionProvider(
        IMongoDatabaseProvider databaseProvider,
        IMongoCollectionNameResolver collectionNameResolver)
    {
        _databaseProvider = databaseProvider;
        _collectionNameResolver = collectionNameResolver;
    }

    public IMongoCollection<TDocument> GetCollection<TDocument>()
    {
        object boxed = _collections.GetOrAdd(typeof(TDocument), static (type, state) =>
        {
            var (provider, resolver) = ((IMongoDatabaseProvider, IMongoCollectionNameResolver))state!;
            string collectionName = resolver.Resolve<TDocument>();
            return provider.Database.GetCollection<TDocument>(collectionName);
        }, (_databaseProvider, _collectionNameResolver));

        return (IMongoCollection<TDocument>)boxed;
    }
}
