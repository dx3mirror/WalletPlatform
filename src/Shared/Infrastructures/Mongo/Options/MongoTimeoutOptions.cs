namespace WalletPlatform.Shared.Infrastructures.Mongo.Options;

/// <summary>
/// Таймауты MongoDB клиента (в миллисекундах).
/// </summary>
public sealed class MongoTimeoutOptions
{
    public int ConnectTimeoutMs { get; set; } = 3000;

    public int ServerSelectionTimeoutMs { get; set; } = 3000;

    public int SocketTimeoutMs { get; set; } = 5000;

    public int WaitQueueTimeoutMs { get; set; } = 1500;
}
