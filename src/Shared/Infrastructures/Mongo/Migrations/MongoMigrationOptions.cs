namespace WalletPlatform.Shared.Infrastructures.Mongo.Migrations;

/// <summary>
/// Настройки запуска MongoDB миграций.
/// </summary>
public sealed class MongoMigrationOptions
{
    /// <summary>
    /// Включает запуск миграций.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Имя коллекции, где хранятся примененные миграции.
    /// </summary>
    public string MigrationsCollectionName { get; set; } = "__mongo_migrations";

    /// <summary>
    /// Имя коллекции блокировки запуска.
    /// </summary>
    public string LockCollectionName { get; set; } = "__mongo_migration_locks";

    /// <summary>
    /// TTL блокировки в секундах.
    /// </summary>
    public int LockTtlSeconds { get; set; } = 120;
}
