using MongoDB.Driver;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Migrations;

/// <summary>
/// Описывает одну миграцию MongoDB.
/// </summary>
public interface IMongoMigration
{
    /// <summary>
    /// Уникальный идентификатор миграции.
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Применяет изменения в базе.
    /// </summary>
    Task UpAsync(IMongoDatabase database, CancellationToken cancellationToken);
}
