using MongoDB.Bson;
using MongoDB.Bson.Serialization.Conventions;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Serialization;

/// <summary>
/// Глобальная регистрация конвенций сериализации Mongo (однократно на процесс).
/// </summary>
internal static class MongoSerializationRegistrar
{
    private static int _initialized;

    public static void EnsureRegistered()
    {
        if (Interlocked.Exchange(ref _initialized, 1) == 1)
        {
            return;
        }

        var pack = new ConventionPack
        {
            new IgnoreExtraElementsConvention(true),
            new IgnoreIfNullConvention(true),
            new EnumRepresentationConvention(BsonType.String),
            new CamelCaseElementNameConvention()
        };

        ConventionRegistry.Register("walletplatform.mongo.conventions", pack, _ => true);
    }
}
