namespace WalletPlatform.Shared.Infrastructures.Mongo.Migrations;

/// <summary>
/// Запускает непримененные MongoDB миграции.
/// </summary>
public interface IMongoMigrationRunner
{
    Task RunAsync(CancellationToken cancellationToken);
}
