using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using WalletPlatform.Shared.Infrastructures.Outbox;
using WalletPlatform.Shared.Infrastructures.Postgres.Configurations;
using WalletPlatform.Shared.Infrastructures.Postgres.Repositories;
using WalletPlatform.Shared.Infrastructures.Postgres.Session;

namespace WalletPlatform.Shared.Infrastructures.Postgres.Extensions;

/// <summary>
/// Регистрация PostgreSQL data access.
/// </summary>
/// <remarks>
/// Optimizations:
/// - DbContextPool для переиспользования контекстов
/// - Singleton DataSource с connection pooling
/// - Scoped Repository и Session
/// </remarks>
public static class DataAccessRegistrar
{
    /// <summary>
    /// Размер пула DbContext по умолчанию.
    /// </summary>
    public const int DefaultPoolSize = 128;

    /// <summary>
    /// Регистрирует PostgreSQL data access с pooling.
    /// </summary>
    public static IServiceCollection AddPostgresDataAccess<TDbContext, TDbContextConfigurator>(
        this IServiceCollection services)
        where TDbContext : DbContext
        where TDbContextConfigurator : class, IDbContextOptionsConfigurator<TDbContext>
    {
        return services.AddPostgresDataAccess<TDbContext, TDbContextConfigurator>(
            DefaultPoolSize,
            _ => { });
    }

    /// <summary>
    /// Регистрирует PostgreSQL data access с кастомным размером пула.
    /// </summary>
    public static IServiceCollection AddPostgresDataAccess<TDbContext, TDbContextConfigurator>(
        this IServiceCollection services,
        int poolSize)
        where TDbContext : DbContext
        where TDbContextConfigurator : class, IDbContextOptionsConfigurator<TDbContext>
    {
        return services.AddPostgresDataAccess<TDbContext, TDbContextConfigurator>(
            poolSize,
            _ => { });
    }

    /// <summary>
    /// Регистрирует PostgreSQL data access с кастомными Npgsql опциями.
    /// </summary>
    public static IServiceCollection AddPostgresDataAccess<TDbContext, TDbContextConfigurator>(
        this IServiceCollection services,
        Action<NpgsqlDbContextOptionsBuilder> npgsqlOptionsAction)
        where TDbContext : DbContext
        where TDbContextConfigurator : class, IDbContextOptionsConfigurator<TDbContext>
    {
        return services.AddPostgresDataAccess<TDbContext, TDbContextConfigurator>(
            DefaultPoolSize,
            npgsqlOptionsAction);
    }

    /// <summary>
    /// Регистрирует PostgreSQL data access с полной конфигурацией.
    /// </summary>
    public static IServiceCollection AddPostgresDataAccess<TDbContext, TDbContextConfigurator>(
        this IServiceCollection services,
        int poolSize,
        Action<NpgsqlDbContextOptionsBuilder> npgsqlOptionsAction)
        where TDbContext : DbContext
        where TDbContextConfigurator : class, IDbContextOptionsConfigurator<TDbContext>
    {
        // Singleton конфигуратор (содержит кэшированный DataSource)
        services.AddSingleton<IDbContextOptionsConfigurator<TDbContext>, TDbContextConfigurator>();

        // DbContext Pool — переиспользование контекстов
        services.AddDbContextPool<TDbContext>(
            (serviceProvider, optionsBuilder) =>
            {
                var configurator = serviceProvider.GetRequiredService<IDbContextOptionsConfigurator<TDbContext>>();
                configurator.Configure((DbContextOptionsBuilder<TDbContext>)optionsBuilder, npgsqlOptionsAction);
            },
            poolSize);

        // Scoped DbContext alias
        services.AddScoped<DbContext>(sp => sp.GetRequiredService<TDbContext>());

        // Repository и Session
        services.AddScoped(typeof(IRepository<>), typeof(EntityFrameworkRepository<>));
        services.AddScoped<IDataSessionFactory, EntityFrameworkDataSessionFactory>();

        return services;
    }

    /// <summary>
    /// Регистрирует IOutboxRepository и Lazy&lt;IOutboxRepository&gt; (репозиторий и DbContext создаются только при первом обращении к .Value).
    /// Вызывать после AddPostgresDataAccess для хоста с Outbox-таблицей.
    /// </summary>
    public static IServiceCollection AddOutboxRepository(this IServiceCollection services)
    {
        services.AddScoped<IOutboxRepository, OutboxRepository>();
        services.AddScoped(sp => new Lazy<IOutboxRepository>(() => sp.GetRequiredService<IOutboxRepository>()));
        return services;
    }
}
