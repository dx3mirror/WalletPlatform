using System.Data;

namespace WalletPlatform.Shared.Infrastructures.Dapper;

/// <summary>
/// Фабрика соединений для Dapper.
/// </summary>
public interface IDapperConnectionFactory
{
    /// <summary>
    /// Создаёт соединение (открывается при первом запросе).
    /// </summary>
    IDbConnection CreateConnection();

    /// <summary>
    /// Создаёт и открывает соединение.
    /// </summary>
    Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken);
}

