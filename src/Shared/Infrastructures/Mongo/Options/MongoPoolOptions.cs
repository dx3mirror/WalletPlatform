namespace WalletPlatform.Shared.Infrastructures.Mongo.Options;

/// <summary>
/// Параметры пула соединений MongoDB.
/// </summary>
public sealed class MongoPoolOptions
{
    /// <summary>
    /// Максимальный размер пула соединений.
    /// </summary>
    public int MaxConnectionPoolSize { get; set; } = 200;

    /// <summary>
    /// Минимальный размер пула соединений.
    /// </summary>
    public int MinConnectionPoolSize { get; set; } = 10;

    /// <summary>
    /// Максимальное число конкурентных подключений в фазе establishing.
    /// </summary>
    public int MaxConnecting { get; set; } = 8;
}
