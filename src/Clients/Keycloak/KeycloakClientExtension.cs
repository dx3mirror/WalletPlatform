using IdentityModel.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WalletPlatform.Clients.Keycloak.Authorization;
using WalletPlatform.Clients.Keycloak.Authorization.Implementations.Providers;
using WalletPlatform.Clients.Keycloak.Authorization.Implementations.Resolvers;
using WalletPlatform.Clients.Keycloak.Authorization.Implementations.Services;
using WalletPlatform.Clients.Keycloak.Authorization.Interfaces;
using WalletPlatform.Clients.Keycloak.ExternalClients.Implementations;
using WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;
using WalletPlatform.Clients.Keycloak.Generated;
using WalletPlatform.Shared.Contracts.Clients.Keycloak;
using WalletPlatform.Shared.Contracts.Exceptions;
using WalletPlatform.Shared.Contracts.Exceptions.Feature;

namespace WalletPlatform.Clients.Keycloak;

/// <summary>
/// Расширение регистрации клиента Keycloak в DI (Authorization, User API, Admin API с client credentials).
/// </summary>
public static class KeycloakClientExtension
{
    private const string MasterRealmTokenPath = "realms/master/protocol/openid-connect/token";

    /// <summary>
    /// Регистрирует клиент Keycloak: опции, client credentials token management, сгенерированный Admin API, Authorization и User API.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Корневая конфигурация приложения.</param>
    /// <returns>Коллекция сервисов для цепочки вызовов.</returns>
    public static IServiceCollection AddKeycloakExternalApiClient(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var optionsSection = ResolveKeycloakOptionsSection(configuration);

        var config = new KeycloakAuthorizationOptions();
        optionsSection.Bind(KeycloakAuthorizationOptions.Scheme, config);

        services.Configure<KeycloakAuthorizationOptions>(opts =>
            optionsSection.Bind(KeycloakAuthorizationOptions.Scheme, opts));

        services.AddAccessTokenManagement(options =>
        {
            options.Client.CacheLifetimeBuffer = 0;
            if (!options.Client.Clients.ContainsKey(KeycloakAuthorizationOptions.Scheme))
            {
                options.Client.Clients.Add(
                    KeycloakAuthorizationOptions.Scheme,
                    CreateClientCredentialsTokenRequest(config));
            }
        });

        var baseUrl = config.ApiAdminBaseUrl
            ?? throw new FeatureConfigurationException("Не задана настройка ApiAdminBaseUrl для Keycloak.");

        services
            .AddHttpClient<IKeycloakGeneratedExternalApiClient, KeycloakGeneratedExternalApiClient>(
                client => client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"))
            .AddClientAccessTokenHandler(KeycloakAuthorizationOptions.Scheme);

        services.AddScoped<IKeycloakAuthorizationApiExternalClient, KeycloakAuthorizationApiExternalClient>();
        services.AddScoped<IKeycloakUserApiExternalClient, KeycloakUserApiExternalClient>();
        services
            .AddTransient<IKeycloakClientSecretResolver, KeycloakClientSecretResolver>()
            .AddTransient<IKeycloakDiscoveryDocumentProvider, KeycloakDiscoveryDocumentProvider>()
            .AddTransient<IKeycloakPasswordTokenProvider, KeycloakPasswordTokenProvider>()
            .AddTransient<IKeycloakRefreshTokenProvider, KeycloakRefreshTokenProvider>()
            .AddTransient<IKeycloakTokenIntrospectionService, KeycloakTokenIntrospectionService>()
            .AddTransient<IKeycloakUserProfileEnsureService, KeycloakUserProfileEnsureService>()
            .AddTransient<IKeycloakUserRegistrationService, KeycloakUserRegistrationService>()
            .AddTransient<IKeycloakUserReadService, KeycloakUserReadService>()
            .AddTransient<IKeycloakUserUpdateService, KeycloakUserUpdateService>()
            .AddTransient(sp => new Lazy<IKeycloakClientSecretResolver>(() => sp.GetRequiredService<IKeycloakClientSecretResolver>()))
            .AddTransient(sp => new Lazy<IKeycloakDiscoveryDocumentProvider>(() => sp.GetRequiredService<IKeycloakDiscoveryDocumentProvider>()))
            .AddTransient(sp => new Lazy<IKeycloakPasswordTokenProvider>(() => sp.GetRequiredService<IKeycloakPasswordTokenProvider>()))
            .AddTransient(sp => new Lazy<IKeycloakRefreshTokenProvider>(() => sp.GetRequiredService<IKeycloakRefreshTokenProvider>()))
            .AddTransient(sp => new Lazy<IKeycloakTokenIntrospectionService>(() => sp.GetRequiredService<IKeycloakTokenIntrospectionService>()))
            .AddTransient(sp => new Lazy<IKeycloakUserRegistrationService>(() => sp.GetRequiredService<IKeycloakUserRegistrationService>()))
            .AddTransient(sp => new Lazy<IKeycloakUserReadService>(() => sp.GetRequiredService<IKeycloakUserReadService>()))
            .AddTransient(sp => new Lazy<IKeycloakUserUpdateService>(() => sp.GetRequiredService<IKeycloakUserUpdateService>()));

        return services;
    }

    /// <summary>
    /// Создаёт запрос client credentials для Admin API Keycloak (realms/master).
    /// </summary>
    /// <param name="options">Настройки Keycloak.</param>
    /// <returns>Запрос токена для добавления в AccessTokenManagement.</returns>
    public static ClientCredentialsTokenRequest CreateClientCredentialsTokenRequest(
        KeycloakAuthorizationOptions options)
    {
        var apiClientSecret = options.ApiClientSecret;
        if (string.IsNullOrEmpty(apiClientSecret))
        {
            apiClientSecret = Environment.GetEnvironmentVariable(
                    KeycloakAuthorizationOptions.ApiClientSecretEnvironmentVariable,
                    EnvironmentVariableTarget.User)
                ?? Environment.GetEnvironmentVariable(
                    KeycloakAuthorizationOptions.ApiClientSecretEnvironmentVariable)
                ?? throw new NotFoundException(
                    "Не задан ApiClientSecret и переменная окружения WALLETPLATFORM_KEYCLOAK_API_CLIENT_SECRET.");
        }

        var baseUrl = (options.ApiAdminBaseUrl ?? "").TrimEnd('/');
        return new ClientCredentialsTokenRequest
        {
            Address = $"{baseUrl}/{MasterRealmTokenPath}",
            ClientId = options.ApiClientId ?? "",
            ClientSecret = apiClientSecret,
            ClientCredentialStyle = ClientCredentialStyle.PostBody
        };
    }

    private static IConfigurationSection ResolveKeycloakOptionsSection(IConfiguration configuration)
    {
        var section = configuration
            .GetSection(KeycloakAuthorizationOptions.AuthorizationSectionsConfigPath)
            .GetChildren()
            .FirstOrDefault(c => c.GetSection(KeycloakAuthorizationOptions.Scheme).Exists());

        return section
            ?? throw new FeatureConfigurationException(
                "В конфигурации не найдена секция Keycloak (Features:Authorization:Sections).");
    }
}
