using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WalletPlatform.Shared.Infrastructures.Migrations.Abstracts;

namespace WalletPlatform.Shared.Infrastructures.Migrations;

/// <summary>
/// Сервис для выполнения миграций и наполнения базы данных.
/// </summary>
public class DatabaseMigrationService : IDatabaseMigrationService
{
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// Конструктор, принимающий провайдер сервисов.
    /// </summary>
    public DatabaseMigrationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    /// <summary>
    /// Выполняет миграции для указанного контекста базы данных.
    /// </summary>
    public async Task ExecuteMigrationsAsync<TContext>(ILogger runnerLogger, CancellationToken cancellationToken) 
        where TContext : DbContext
    {
        runnerLogger.LogInformation("{Method}: Запуск миграции для {ContextName}", 
            nameof(ExecuteMigrationsAsync), typeof(TContext).Name);

        var dbContext = _serviceProvider.CreateScope().ServiceProvider.GetService<TContext>()
            ?? throw new InvalidCastException($"Не удалось получить контекст доступа к базе данных: {typeof(TContext).Name}");

        try
        {
            runnerLogger.LogInformation("{Method}: Попытка подключиться к базе данных", nameof(ExecuteMigrationsAsync));
            await dbContext.Database.MigrateAsync(cancellationToken);
        }
        catch (Exception e)
        {
            runnerLogger.LogError(e, "{Method}: Не удалось подключиться к базе данных", nameof(ExecuteMigrationsAsync));
            throw;
        }

        runnerLogger.LogInformation("{Method}: Все миграции накачены для {ContextName}", 
            nameof(ExecuteMigrationsAsync), typeof(TContext).Name);
    }

    /// <summary>
    /// Выполняет сидинг для указанного контекста базы данных.
    /// </summary>
    public async Task ExecuteSeedingAsync<TContext>(ILogger runnerLogger, CancellationToken cancellationToken) 
        where TContext : DbContext
    {
        runnerLogger.LogInformation("{Method}: Запуск наполнения базы данных для {ContextName}", 
            nameof(ExecuteSeedingAsync), typeof(TContext).Name);

        var dbContext = _serviceProvider.CreateScope().ServiceProvider.GetService<TContext>()
            ?? throw new InvalidCastException($"Не удалось получить контекст доступа к базе данных: {typeof(TContext).Name}");

        var contextType = dbContext.GetType();
        var seedExecutorType = typeof(SeedExecutor<>).MakeGenericType(contextType);
        var seedExecutor = Activator.CreateInstance(seedExecutorType, dbContext) as ISeedExecutor
            ?? throw new InvalidOperationException("Не удалось создать экземпляр SeedExecutor");

        try
        {
            runnerLogger.LogInformation("{Method}: Попытка подключиться к базе данных", nameof(ExecuteSeedingAsync));
            await seedExecutor.RunAsync(cancellationToken);
        }
        catch (Exception e)
        {
            runnerLogger.LogError(e, "{Method}: Не удалось подключиться к базе данных", nameof(ExecuteSeedingAsync));
            throw;
        }

        runnerLogger.LogInformation("{Method}: Наполнение базы завершено для {ContextName}", 
            nameof(ExecuteSeedingAsync), typeof(TContext).Name);
    }
}

