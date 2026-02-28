using IdentityModel.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WalletPlatform.Clients.Keycloak.Authorization.Interfaces;
using WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;
using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Clients.Keycloak.Models.Exceptions;
using WalletPlatform.Shared.Contracts.Clients.Keycloak;
using WalletPlatform.Shared.Contracts.Exceptions.Common;

namespace WalletPlatform.Clients.Keycloak.Authorization.Implementations.Providers;

/// <summary>
/// Реализация поставщика токенов по refresh token.
/// </summary>
public sealed class KeycloakRefreshTokenProvider : IKeycloakRefreshTokenProvider
{
    private const string OpenIdConnectScope = "openid";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IKeycloakDiscoveryDocumentProvider _discoveryDocumentProvider;
    private readonly IKeycloakClientSecretResolver _clientSecretResolver;
    private readonly KeycloakAuthorizationOptions _options;
    private readonly ILogger<KeycloakRefreshTokenProvider> _logger;

    public KeycloakRefreshTokenProvider(
        IHttpClientFactory httpClientFactory,
        IKeycloakDiscoveryDocumentProvider discoveryDocumentProvider,
        IKeycloakClientSecretResolver clientSecretResolver,
        IOptions<KeycloakAuthorizationOptions> options,
        ILogger<KeycloakRefreshTokenProvider> logger)
    {
        _httpClientFactory = httpClientFactory;
        _discoveryDocumentProvider = discoveryDocumentProvider;
        _clientSecretResolver = clientSecretResolver;
        _options = options.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<KeycloakTokenModel> RequestTokensByRefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken)
    {
        try
        {
            using (HttpClient httpClient = _httpClientFactory.CreateClient())
            {
                DiscoveryDocumentResponse discoveryDocumentResponse = await _discoveryDocumentProvider
                    .GetDiscoveryDocumentAsync(httpClient, cancellationToken);

                if (discoveryDocumentResponse is null || string.IsNullOrEmpty(discoveryDocumentResponse.TokenEndpoint))
                {
                    throw new KeycloakApiException("Не удалось получить данные о ссылках для авторизации.");
                }

                if (discoveryDocumentResponse.IsError)
                {
                    throw new KeycloakApiException(
                        "Ошибка при получении документа обнаружения: " + discoveryDocumentResponse.Error);
                }

                string clientSecret = _clientSecretResolver.ResolveClientSecret();

                RefreshTokenRequest refreshTokenRequest = new RefreshTokenRequest
                {
                    RequestUri = new Uri(discoveryDocumentResponse.TokenEndpoint),
                    ClientId = _options.ClientId ?? string.Empty,
                    ClientSecret = clientSecret,
                    GrantType = IdentityModel.OidcConstants.GrantTypes.RefreshToken,
                    Method = HttpMethod.Post,
                    RefreshToken = refreshToken,
                    Scope = OpenIdConnectScope
                };

                TokenResponse tokenResponse = await httpClient.RequestRefreshTokenAsync(
                    refreshTokenRequest,
                    cancellationToken);

                if (tokenResponse.IsError)
                {
                    throw new AccessDeniedException(
                        "Не удалось обновить токен. Ошибка: " + tokenResponse.HttpStatusCode + " - " +
                        tokenResponse.Error + " (" + tokenResponse.ErrorDescription + ")");
                }

                return new KeycloakTokenModel
                {
                    AccessToken = tokenResponse.AccessToken ?? string.Empty,
                    RefreshToken = tokenResponse.RefreshToken,
                    ExpiresIn = tokenResponse.ExpiresIn
                };
            }
        }
        catch (AccessDeniedException)
        {
            throw;
        }
        catch (Exception exception)
        {
            if (_logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug(exception, "Не удалось обновить токен. RefreshToken: {RefreshToken}", refreshToken);
            }

            throw new AccessDeniedException("При обновлении токена произошла ошибка.");
        }
    }
}
