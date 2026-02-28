namespace WalletPlatform.Shared.Infrastructures.ClickHouse.Options;

public sealed class ClickHouseOptions
{
    public const string SectionName = "ClickHouse";

    public string? ConnectionString { get; set; }

    public string ConnectionStringName { get; set; } = "ClickHouse";

    public string Database { get; set; } = "default";

    public int CommandTimeoutSeconds { get; set; } = 30;

    public int MaxConnectionsPerServer { get; set; } = 128;
}
