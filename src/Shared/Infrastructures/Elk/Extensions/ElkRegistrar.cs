using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WalletPlatform.Shared.Infrastructures.Elk.Clients;
using WalletPlatform.Shared.Infrastructures.Elk.Options;

namespace WalletPlatform.Shared.Infrastructures.Elk.Extensions;

public static class ElkRegistrar
{
    public static IServiceCollection AddElkInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services.AddElkInfrastructure(configuration, ElkOptions.SectionName);
    }

    public static IServiceCollection AddElkInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName)
    {
        ConfigureOptions(services, configuration, sectionName);
        ConfigureClient(services, configuration, sectionName);

        return services;
    }

    private static void ConfigureOptions(
        IServiceCollection services,
        IConfiguration configuration,
        string sectionName)
    {
        services
            .AddOptions<ElkOptions>()
            .Bind(configuration.GetSection(sectionName))
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<ElkOptions>, ElkOptionsValidator>();
    }

    private static void ConfigureClient(
        IServiceCollection services,
        IConfiguration configuration,
        string sectionName)
    {
        services
            .AddHttpClient<IElkClient, ElkClient>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<ElkOptions>>().Value;
                string connectionString = ResolveConnectionString(configuration, options, sectionName);
                client.BaseAddress = new Uri(connectionString, UriKind.Absolute);
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);

                AuthenticationHeaderValue? authHeader = BuildAuthorizationHeader(options);
                if (authHeader is not null)
                {
                    client.DefaultRequestHeaders.Authorization = authHeader;
                }
            })
            .ConfigurePrimaryHttpMessageHandler(sp =>
            {
                var options = sp.GetRequiredService<IOptions<ElkOptions>>().Value;
                return new SocketsHttpHandler
                {
                    MaxConnectionsPerServer = options.MaxConnectionsPerServer,
                    PooledConnectionLifetime = TimeSpan.FromMinutes(10),
                    AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
                };
            });
    }

    private static AuthenticationHeaderValue? BuildAuthorizationHeader(ElkOptions options)
    {
        if (!string.IsNullOrWhiteSpace(options.ApiKey))
        {
            return new AuthenticationHeaderValue("ApiKey", options.ApiKey.Trim());
        }

        if (string.IsNullOrWhiteSpace(options.Username))
        {
            return null;
        }

        string raw = $"{options.Username}:{options.Password}";
        string basic = Convert.ToBase64String(Encoding.UTF8.GetBytes(raw));
        return new AuthenticationHeaderValue("Basic", basic);
    }

    private static string ResolveConnectionString(
        IConfiguration configuration,
        ElkOptions options,
        string sectionName)
    {
        if (!string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            return options.ConnectionString.Trim();
        }

        string? fromConnectionStrings = configuration.GetConnectionString(options.ConnectionStringName);
        if (!string.IsNullOrWhiteSpace(fromConnectionStrings))
        {
            return fromConnectionStrings.Trim();
        }

        throw new InvalidOperationException(
            $"Elk connection string not found. Set '{sectionName}:ConnectionString' " +
            $"or 'ConnectionStrings:{options.ConnectionStringName}'.");
    }
}
