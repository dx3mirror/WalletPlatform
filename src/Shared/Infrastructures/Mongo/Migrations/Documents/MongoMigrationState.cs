using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Migrations.Documents;

internal sealed class MongoMigrationState
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; } = string.Empty;

    public DateTime AppliedAtUtc { get; set; }
}
