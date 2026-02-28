using Microsoft.Extensions.Options;
using WalletPlatform.Clients.Keycloak.Authorization.Interfaces;
using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Clients.Keycloak.Models.Exceptions;
using WalletPlatform.Shared.Contracts.Clients.Keycloak;

namespace WalletPlatform.Clients.Keycloak.Authorization.Implementations.Resolvers;

/// <summary>
/// Реализация резолвера секрета клиента Keycloak.
/// </summary>
public sealed class KeycloakClientSecretResolver : IKeycloakClientSecretResolver
{
    private const string ClientSecretEnvironmentVariableName = "WALLETPLATFORM_KEYCLOAK_CLIENT_SECRET";

    private readonly KeycloakAuthorizationOptions _options;

    public KeycloakClientSecretResolver(IOptions<KeycloakAuthorizationOptions> options)
    {
        _options = options.Value;
    }

    /// <inheritdoc />
    public string ResolveClientSecret()
    {
        string? clientSecret = _options.ClientSecret;
        if (string.IsNullOrEmpty(clientSecret))
        {
            clientSecret = Environment.GetEnvironmentVariable(
                ClientSecretEnvironmentVariableName,
                EnvironmentVariableTarget.User);
        }
        if (string.IsNullOrEmpty(clientSecret))
        {
            clientSecret = Environment.GetEnvironmentVariable(ClientSecretEnvironmentVariableName);
        }
        if (string.IsNullOrEmpty(clientSecret))
        {
            throw new KeycloakApiException(
                "Не задан ClientSecret в настройках Keycloak и переменная окружения " +
                ClientSecretEnvironmentVariableName + ".");
        }

        return clientSecret;
    }
}
