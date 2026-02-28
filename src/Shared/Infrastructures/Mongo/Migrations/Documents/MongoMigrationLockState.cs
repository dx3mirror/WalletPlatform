using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Migrations.Documents;

internal sealed class MongoMigrationLockState
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; } = string.Empty;

    public string OwnerId { get; set; } = string.Empty;

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
