using IdentityModel.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WalletPlatform.Clients.Keycloak.Authorization.Interfaces;
using WalletPlatform.Clients.Keycloak.Models.Exceptions;
using WalletPlatform.Shared.Contracts.Clients.Keycloak;

namespace WalletPlatform.Clients.Keycloak.Authorization.Implementations.Providers;

/// <summary>
/// Реализация поставщика документа обнаружения Keycloak (OpenID Connect discovery).
/// </summary>
public sealed class KeycloakDiscoveryDocumentProvider : IKeycloakDiscoveryDocumentProvider
{
    private readonly KeycloakAuthorizationOptions _options;

    public KeycloakDiscoveryDocumentProvider(
        IOptions<KeycloakAuthorizationOptions> options)
    {
        _options = options.Value;
    }

    /// <inheritdoc />
    public async Task<DiscoveryDocumentResponse> GetDiscoveryDocumentAsync(
        HttpClient httpClient,
        CancellationToken cancellationToken)
    {
        string? address = _options.MetadataAddress ?? _options.Authority;
        if (string.IsNullOrWhiteSpace(address))
        {
            throw new KeycloakApiException("Не задан MetadataAddress или Authority в настройках Keycloak.");
        }

        DiscoveryDocumentRequest request = new DiscoveryDocumentRequest
        {
            Address = address,
            Policy = new DiscoveryPolicy
            {
                RequireHttps = _options.RequireHttpsMetadata
            }
        };

        DiscoveryDocumentResponse response = await httpClient.GetDiscoveryDocumentAsync(request, cancellationToken);
        return response;
    }
}
