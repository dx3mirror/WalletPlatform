namespace WalletPlatform.Shared.Infrastructures.Elk.Options;

public sealed class ElkOptions
{
    public const string SectionName = "Elk";

    public string? ConnectionString { get; set; }

    public string ConnectionStringName { get; set; } = "Elk";

    public string IndexPrefix { get; set; } = "walletplatform";

    public int TimeoutSeconds { get; set; } = 10;

    public int MaxConnectionsPerServer { get; set; } = 128;

    public string? ApiKey { get; set; }

    public string? Username { get; set; }

    public string? Password { get; set; }
}
