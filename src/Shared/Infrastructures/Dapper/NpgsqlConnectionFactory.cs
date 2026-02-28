using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace WalletPlatform.Shared.Infrastructures.Dapper;

/// <summary>
/// Фабрика Npgsql соединений для Dapper.
/// </summary>
/// <remarks>
/// Optimizations:
/// - NpgsqlDataSource для connection pooling (managed by Npgsql)
/// - Соединения переиспользуются из пула
/// - Thread-safe
/// </remarks>
public class NpgsqlConnectionFactory : IDapperConnectionFactory, IDisposable
{
    private readonly NpgsqlDataSource _dataSource;
    private bool _disposed;

    public NpgsqlConnectionFactory(IConfiguration configuration, string connectionStringName)
    {
        var connectionString = configuration.GetConnectionString(connectionStringName)
            ?? Environment.GetEnvironmentVariable("CONNECTION_STRING")
            ?? throw new InvalidOperationException($"Connection string '{connectionStringName}' not found.");

        var builder = new NpgsqlDataSourceBuilder(connectionString);
        ConfigureDataSource(builder);
        _dataSource = builder.Build();
    }

    public NpgsqlConnectionFactory(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        var builder = new NpgsqlDataSourceBuilder(connectionString);
        ConfigureDataSource(builder);
        _dataSource = builder.Build();
    }

    /// <summary>
    /// Конфигурация NpgsqlDataSource.
    /// Переопределить в наследниках для enum mappings.
    /// </summary>
    protected virtual void ConfigureDataSource(NpgsqlDataSourceBuilder builder)
    {
        // Можно добавить: builder.MapEnum<T>()
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IDbConnection CreateConnection()
    {
        ThrowIfDisposed();
        return _dataSource.CreateConnection();
    }

    /// <inheritdoc/>
    public async Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken)
    {
        ThrowIfDisposed();
        var connection = _dataSource.CreateConnection();
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        return connection;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _dataSource.Dispose();
        _disposed = true;
    }
}

