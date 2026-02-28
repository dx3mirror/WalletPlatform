using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace WalletPlatform.Shared.Infrastructures.Dapper.Extensions;

/// <summary>
/// Регистрация Dapper инфраструктуры.
/// </summary>
public static class DapperRegistrar
{
    /// <summary>
    /// Регистрирует Dapper с PostgreSQL.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="connectionStringName">Имя строки подключения в appsettings.</param>
    public static IServiceCollection AddDapperPostgres(
        this IServiceCollection services,
        string connectionStringName)
    {
        // Singleton фабрика соединений (NpgsqlDataSource с pooling)
        services.AddSingleton<IDapperConnectionFactory>(sp =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            return new NpgsqlConnectionFactory(configuration, connectionStringName);
        });

        // Scoped executor (один на request)
        services.AddScoped<ISqlExecutor, SqlExecutor>();

        return services;
    }

    /// <summary>
    /// Регистрирует Dapper с явной строкой подключения.
    /// </summary>
    public static IServiceCollection AddDapperPostgres(
        this IServiceCollection services,
        Func<IServiceProvider, string> connectionStringFactory)
    {
        services.AddSingleton<IDapperConnectionFactory>(sp =>
        {
            var connectionString = connectionStringFactory(sp);
            return new NpgsqlConnectionFactory(connectionString);
        });

        services.AddScoped<ISqlExecutor, SqlExecutor>();

        return services;
    }

    /// <summary>
    /// Регистрирует кастомную фабрику соединений.
    /// </summary>
    public static IServiceCollection AddDapper<TConnectionFactory>(this IServiceCollection services)
        where TConnectionFactory : class, IDapperConnectionFactory
    {
        services.AddSingleton<IDapperConnectionFactory, TConnectionFactory>();
        services.AddScoped<ISqlExecutor, SqlExecutor>();

        return services;
    }
}
