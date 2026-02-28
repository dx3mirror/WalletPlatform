using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WalletPlatform.Shared.Infrastructures.ClickHouse.Clients;
using WalletPlatform.Shared.Infrastructures.ClickHouse.Options;

namespace WalletPlatform.Shared.Infrastructures.ClickHouse.Extensions;

public static class ClickHouseRegistrar
{
    public static IServiceCollection AddClickHouseInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services.AddClickHouseInfrastructure(configuration, ClickHouseOptions.SectionName);
    }

    public static IServiceCollection AddClickHouseInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName)
    {
        services
            .AddOptions<ClickHouseOptions>()
            .Bind(configuration.GetSection(sectionName))
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<ClickHouseOptions>, ClickHouseOptionsValidator>();

        services.AddHttpClient<IClickHouseClient, ClickHouseClient>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<ClickHouseOptions>>().Value;
            string connectionString = ResolveConnectionString(configuration, options);
            client.BaseAddress = new Uri(connectionString, UriKind.Absolute);
            client.Timeout = TimeSpan.FromSeconds(options.CommandTimeoutSeconds);
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("text/plain"));
        })
        .ConfigurePrimaryHttpMessageHandler(sp =>
        {
            var options = sp.GetRequiredService<IOptions<ClickHouseOptions>>().Value;
            return new SocketsHttpHandler
            {
                MaxConnectionsPerServer = options.MaxConnectionsPerServer,
                PooledConnectionLifetime = TimeSpan.FromMinutes(10),
                AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
            };
        });

        return services;
    }

    private static string ResolveConnectionString(IConfiguration configuration, ClickHouseOptions options)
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
            $"ClickHouse connection string not found. Set '{ClickHouseOptions.SectionName}:ConnectionString' " +
            $"or 'ConnectionStrings:{options.ConnectionStringName}'.");
    }
}
