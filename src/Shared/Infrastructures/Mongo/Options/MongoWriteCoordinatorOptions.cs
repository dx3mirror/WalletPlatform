namespace WalletPlatform.Shared.Infrastructures.Mongo.Options;

/// <summary>
/// Настройки batched writer на Channel.
/// </summary>
public sealed class MongoWriteCoordinatorOptions
{
    /// <summary>
    /// Емкость очереди входящих операций.
    /// </summary>
    public int ChannelCapacity { get; set; } = 50_000;

    /// <summary>
    /// Максимальный размер пачки на один flush.
    /// </summary>
    public int BatchSize { get; set; } = 500;

    /// <summary>
    /// Интервал flush в миллисекундах.
    /// </summary>
    public int FlushIntervalMs { get; set; } = 8;

    /// <summary>
    /// Максимальное число параллельных flush по разным коллекциям.
    /// </summary>
    public int MaxCollectionParallelism { get; set; } = 4;

    /// <summary>
    /// Порядок операций внутри bulk запроса.
    /// </summary>
    public bool IsOrdered { get; set; } = false;
}
