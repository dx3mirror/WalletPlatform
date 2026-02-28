using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using WalletPlatform.Shared.Infrastructures.Postgres.Configurations;

namespace WalletPlatform.Shared.Infrastructures.Postgres.Configurators;

/// <summary>
/// Базовый класс конфигуратора PostgreSQL DbContext.
/// </summary>
/// <remarks>
/// Optimizations:
/// - Connection pooling через NpgsqlDataSource
/// - Prepared statements
/// - Multiplexing (опционально)
/// </remarks>
public abstract class BaseDbContextConfigurator<TDbContext> : IDbContextOptionsConfigurator<TDbContext>
    where TDbContext : DbContext
{
    private readonly IConfiguration _configuration;
    private readonly ILoggerFactory _loggerFactory;

    private NpgsqlDataSource? _dataSource;
    private readonly object _dataSourceLock = new();

    protected BaseDbContextConfigurator(IConfiguration configuration, ILoggerFactory loggerFactory)
    {
        _configuration = configuration;
        _loggerFactory = loggerFactory;
    }

    /// <summary>
    /// Имя строки подключения в appsettings.
    /// </summary>
    protected abstract string ConnectionStringName { get; }

    /// <summary>
    /// Включить sensitive data logging (только для dev).
    /// </summary>
    protected virtual bool EnableSensitiveDataLogging => false;

    /// <summary>
    /// Включить детальные ошибки (только для dev).
    /// </summary>
    protected virtual bool EnableDetailedErrors => false;

    /// <summary>
    /// Размер пула команд (default: 128).
    /// </summary>
    protected virtual int CommandBatchSize => 128;

    /// <inheritdoc />
    public void Configure(DbContextOptionsBuilder<TDbContext> optionsBuilder)
    {
        Configure(optionsBuilder, _ => { });
    }

    /// <inheritdoc/>
    public void Configure(
        DbContextOptionsBuilder<TDbContext> optionsBuilder,
        Action<NpgsqlDbContextOptionsBuilder> npgsqlOptionsAction)
    {
        var dataSource = GetOrCreateDataSource();

        optionsBuilder
            .UseLoggerFactory(_loggerFactory)
            .UseNpgsql(dataSource, npgsqlOptions =>
            {
                // Performance optimizations
                npgsqlOptions.CommandTimeout(30);
                npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorCodesToAdd: null);

                // Batch size для bulk operations
                npgsqlOptions.MaxBatchSize(CommandBatchSize);

                // User customizations
                npgsqlOptionsAction(npgsqlOptions);
            });

        // Dev options
        if (EnableSensitiveDataLogging)
            optionsBuilder.EnableSensitiveDataLogging();
        if (EnableDetailedErrors)
            optionsBuilder.EnableDetailedErrors();
    }

    /// <summary>
    /// Получает или создаёт кэшированный NpgsqlDataSource.
    /// Thread-safe, double-checked locking.
    /// </summary>
    private NpgsqlDataSource GetOrCreateDataSource()
    {
        if (_dataSource is not null)
            return _dataSource;

        lock (_dataSourceLock)
        {
            if (_dataSource is not null)
                return _dataSource;

            var connectionString = _configuration.GetConnectionString(ConnectionStringName)
                ?? Environment.GetEnvironmentVariable("CONNECTION_STRING")
                ?? throw new InvalidOperationException(
                    $"Connection string '{ConnectionStringName}' not found.");

            var builder = new NpgsqlDataSourceBuilder(connectionString);

            // Настройка производительности
            ConfigureDataSource(builder);

            _dataSource = builder.Build();
            return _dataSource;
        }
    }

    /// <summary>
    /// Конфигурация NpgsqlDataSource (enum mappings, type handlers).
    /// Переопределить в наследниках для регистрации enum типов.
    /// </summary>
    protected virtual void ConfigureDataSource(NpgsqlDataSourceBuilder builder)
    {
        // Пример: builder.MapEnum<MyEnum>("myenum");
    }
}
