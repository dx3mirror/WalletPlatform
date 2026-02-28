namespace WalletPlatform.Shared.Infrastructures.ClickHouse.Clients;

public interface IClickHouseClient
{
    Task<int> ExecuteAsync(string sql, CancellationToken cancellationToken = default);

    Task<string> QueryRawAsync(string sql, CancellationToken cancellationToken = default);
}
