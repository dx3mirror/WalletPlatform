namespace WalletPlatform.Shared.Infrastructures.Mongo.Configuration;

/// <summary>
/// Разрешает имя коллекции для доменного типа.
/// </summary>
public interface IMongoCollectionNameResolver
{
    string Resolve<TDocument>();
}
