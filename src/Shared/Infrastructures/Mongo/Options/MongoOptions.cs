namespace WalletPlatform.Shared.Infrastructures.Mongo.Options;

/// <summary>
/// Настройки подключения и производительности MongoDB.
/// </summary>
public sealed class MongoOptions
{
    public const string SectionName = "Mongo";

    /// <summary>
    /// Явная строка подключения (имеет приоритет).
    /// </summary>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// Имя строки подключения в секции ConnectionStrings.
    /// </summary>
    public string ConnectionStringName { get; set; } = "Mongo";

    /// <summary>
    /// Имя базы MongoDB.
    /// </summary>
    public string DatabaseName { get; set; } = string.Empty;

    /// <summary>
    /// Логическое имя приложения для telemetry/monitoring на стороне Mongo.
    /// </summary>
    public string ApplicationName { get; set; } = "WalletPlatform";

    /// <summary>
    /// Повтор чтений при временных сетевых ошибках.
    /// </summary>
    public bool RetryReads { get; set; } = true;

    /// <summary>
    /// Повтор записей при временных сетевых ошибках.
    /// </summary>
    public bool RetryWrites { get; set; } = true;

    /// <summary>
    /// Настройки пула соединений.
    /// </summary>
    public MongoPoolOptions Pool { get; set; } = new();

    /// <summary>
    /// Таймауты клиента MongoDB.Driver.
    /// </summary>
    public MongoTimeoutOptions Timeouts { get; set; } = new();

    /// <summary>
    /// Явные имена коллекций: ключ = FullName или Name типа, значение = имя коллекции.
    /// </summary>
    public Dictionary<string, string> Collections { get; set; } = [];

    /// <summary>
    /// Настройки координатора batched-записей.
    /// </summary>
    public MongoWriteCoordinatorOptions WriteCoordinator { get; set; } = new();

    /// <summary>
    /// Настройки выполнения миграций MongoDB.
    /// </summary>
    public Migrations.MongoMigrationOptions Migrations { get; set; } = new();
}
