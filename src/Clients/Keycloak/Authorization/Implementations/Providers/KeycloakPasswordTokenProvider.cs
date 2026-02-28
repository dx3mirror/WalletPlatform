using IdentityModel.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using WalletPlatform.Clients.Keycloak.Authorization.Interfaces;
using WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;
using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Shared.Contracts.Clients.Keycloak;
using static IdentityModel.OidcConstants;

namespace WalletPlatform.Clients.Keycloak.Authorization.Implementations.Providers;

/// <summary>
/// Реализация поставщика токенов по логину и паролю (Keycloak Direct Grant).
/// </summary>
public sealed class KeycloakPasswordTokenProvider : IKeycloakPasswordTokenProvider
{
    private const string OpenIdConnectScope = "openid";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IKeycloakDiscoveryDocumentProvider _discoveryDocumentProvider;
    private readonly IKeycloakClientSecretResolver _clientSecretResolver;
    private readonly KeycloakAuthorizationOptions _options;
    private readonly ILogger<KeycloakPasswordTokenProvider> _logger;

    public KeycloakPasswordTokenProvider(
        IHttpClientFactory httpClientFactory,
        IKeycloakDiscoveryDocumentProvider discoveryDocumentProvider,
        IKeycloakClientSecretResolver clientSecretResolver,
        IOptions<KeycloakAuthorizationOptions> options,
        ILogger<KeycloakPasswordTokenProvider> logger)
    {
        _httpClientFactory = httpClientFactory;
        _discoveryDocumentProvider = discoveryDocumentProvider;
        _clientSecretResolver = clientSecretResolver;
        _options = options.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<KeycloakTokenModel?> RequestTokensByPasswordAsync(
        string userName,
        string password,
        CancellationToken cancellationToken)
    {
        try
        {
            using HttpClient httpClient = _httpClientFactory.CreateClient();
            DiscoveryDocumentResponse discoveryDocumentResponse = await _discoveryDocumentProvider
                .GetDiscoveryDocumentAsync(httpClient, cancellationToken);

            if (discoveryDocumentResponse?.TokenEndpoint == null)
            {
                return null;
            }

            string clientSecret = _clientSecretResolver.ResolveClientSecret();

            PasswordTokenRequest passwordTokenRequest = new PasswordTokenRequest
            {
                Address = discoveryDocumentResponse.TokenEndpoint,
                ClientId = _options.ClientId ?? string.Empty,
                ClientSecret = clientSecret,
                UserName = userName,
                Password = password,
                Scope = OpenIdConnectScope
            };

            IdentityModel.Client.TokenResponse tokenResponse = await httpClient.RequestPasswordTokenAsync(
                passwordTokenRequest,
                cancellationToken);

            if (tokenResponse.IsError || tokenResponse.AccessToken == null)
            {
                if (_logger.IsEnabled(LogLevel.Warning))
                {
                    _logger.LogWarning(
                        "Keycloak отклонил вход: {Error} — {ErrorDescription}",
                        tokenResponse.Error,
                        tokenResponse.ErrorDescription);
                }
                
                return null;
            }

            return new KeycloakTokenModel
            {
                AccessToken = tokenResponse.AccessToken,
                RefreshToken = tokenResponse.RefreshToken,
                ExpiresIn = tokenResponse.ExpiresIn
            };
        }
        catch (Exception exception)
        {
            if (_logger.IsEnabled(LogLevel.Warning))
            {
                _logger.LogWarning(exception, "Ошибка входа по email {Email}.", userName);
            }
            return null;
        }
    }
}
