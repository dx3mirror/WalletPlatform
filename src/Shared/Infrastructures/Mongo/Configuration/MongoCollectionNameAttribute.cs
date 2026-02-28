namespace WalletPlatform.Shared.Infrastructures.Mongo.Configuration;

/// <summary>
/// Явно задаёт имя Mongo-коллекции для типа.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class MongoCollectionNameAttribute : Attribute
{
    public string CollectionName { get; }

    public MongoCollectionNameAttribute(string collectionName)
    {
        if (string.IsNullOrWhiteSpace(collectionName))
        {
            throw new ArgumentException("Collection name must not be empty.", nameof(collectionName));
        }

        CollectionName = collectionName.Trim();
    }
}
