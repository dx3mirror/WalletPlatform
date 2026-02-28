using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using WalletPlatform.Shared.Infrastructures.Mongo.Configuration;
using WalletPlatform.Shared.Infrastructures.Mongo.Migrations;
using WalletPlatform.Shared.Infrastructures.Mongo.Options;
using WalletPlatform.Shared.Infrastructures.Mongo.Providers;
using WalletPlatform.Shared.Infrastructures.Mongo.Repositories;
using WalletPlatform.Shared.Infrastructures.Mongo.Serialization;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Extensions;

/// <summary>
/// Регистрирует MongoClient, провайдеры базы/коллекций и репозитории Mongo.
/// </summary>
public static class MongoRegistrar
{
    public static IServiceCollection AddMongoInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services.AddMongoInfrastructure(configuration, MongoOptions.SectionName);
    }

    public static IServiceCollection AddMongoInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName)
    {
        services
            .AddOptions<MongoOptions>()
            .Bind(configuration.GetSection(sectionName))
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<MongoOptions>, MongoOptionsValidator>();

        services.AddSingleton<IMongoClient>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<MongoOptions>>().Value;
            string connectionString = ResolveConnectionString(configuration, options);

            var settings = MongoClientSettings.FromConnectionString(connectionString);
            settings.ApplicationName = options.ApplicationName;
            settings.RetryReads = options.RetryReads;
            settings.RetryWrites = options.RetryWrites;
            settings.MaxConnectionPoolSize = options.Pool.MaxConnectionPoolSize;
            settings.MinConnectionPoolSize = options.Pool.MinConnectionPoolSize;
            settings.MaxConnecting = options.Pool.MaxConnecting;
            settings.ConnectTimeout = TimeSpan.FromMilliseconds(options.Timeouts.ConnectTimeoutMs);
            settings.ServerSelectionTimeout = TimeSpan.FromMilliseconds(options.Timeouts.ServerSelectionTimeoutMs);
            settings.SocketTimeout = TimeSpan.FromMilliseconds(options.Timeouts.SocketTimeoutMs);
            settings.WaitQueueTimeout = TimeSpan.FromMilliseconds(options.Timeouts.WaitQueueTimeoutMs);

            MongoSerializationRegistrar.EnsureRegistered();
            return new MongoClient(settings);
        });

        services.AddSingleton<IMongoDatabaseProvider, MongoDatabaseProvider>();
        services.AddSingleton<IMongoCollectionNameResolver, MongoCollectionNameResolver>();
        services.AddSingleton<IMongoCollectionProvider, MongoCollectionProvider>();

        services.AddScoped(typeof(IMongoRepository<>), typeof(MongoRepository<>));
        services.AddScoped<IMongoDirectRepository, MongoDirectRepository>();
        services.AddSingleton<MongoWriteCoordinator>();
        services.AddSingleton<IMongoWriteCoordinator>(sp => sp.GetRequiredService<MongoWriteCoordinator>());
        services.AddHostedService(sp => sp.GetRequiredService<MongoWriteCoordinator>());
        services.AddSingleton<IMongoMigrationRunner, MongoMigrationRunner>();
        return services;
    }

    private static string ResolveConnectionString(IConfiguration configuration, MongoOptions options)
    {
        if (!string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            return options.ConnectionString.Trim();
        }

        string? fromConnectionStrings = configuration.GetConnectionString(options.ConnectionStringName);
        if (!string.IsNullOrWhiteSpace(fromConnectionStrings))
        {
            return fromConnectionStrings;
        }

        throw new InvalidOperationException(
            $"Mongo connection string not found. Set '{MongoOptions.SectionName}:ConnectionString' " +
            $"or 'ConnectionStrings:{options.ConnectionStringName}'.");
    }
}
