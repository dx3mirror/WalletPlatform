using IdentityModel.Client;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using WalletPlatform.Clients.Keycloak.Authorization.Interfaces;
using WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;
using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Clients.Keycloak.Models.Exceptions;
using WalletPlatform.Shared.Contracts.Clients.Keycloak;

namespace WalletPlatform.Clients.Keycloak.Authorization.Implementations.Services;

/// <summary>
/// Реализация сервиса интроспекции токена Keycloak.
/// </summary>
public sealed class KeycloakTokenIntrospectionService : IKeycloakTokenIntrospectionService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IKeycloakDiscoveryDocumentProvider _discoveryDocumentProvider;
    private readonly IKeycloakClientSecretResolver _clientSecretResolver;
    private readonly KeycloakAuthorizationOptions _options;
    private readonly ILogger<KeycloakTokenIntrospectionService> _logger;

    public KeycloakTokenIntrospectionService(
        IHttpClientFactory httpClientFactory,
        IKeycloakDiscoveryDocumentProvider discoveryDocumentProvider,
        IKeycloakClientSecretResolver clientSecretResolver,
        IOptions<KeycloakAuthorizationOptions> options,
        ILogger<KeycloakTokenIntrospectionService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _discoveryDocumentProvider = discoveryDocumentProvider;
        _clientSecretResolver = clientSecretResolver;
        _options = options.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<KeycloakIntrospectionResultModel> IntrospectTokenAsync(
        string token,
        CancellationToken cancellationToken)
    {
        try
        {
            using HttpClient httpClient = _httpClientFactory.CreateClient();
            DiscoveryDocumentResponse discoveryDocumentResponse = await _discoveryDocumentProvider
                .GetDiscoveryDocumentAsync(httpClient, cancellationToken);

            if (discoveryDocumentResponse == null || string.IsNullOrEmpty(discoveryDocumentResponse.IntrospectionEndpoint))
            {
                throw new KeycloakApiException("Не удалось получить данные о ссылках для валидации токена.");
            }

            string clientSecret = _clientSecretResolver.ResolveClientSecret();

            TokenIntrospectionRequest introspectionRequest = new TokenIntrospectionRequest
            {
                Address = discoveryDocumentResponse.IntrospectionEndpoint,
                ClientId = _options.ClientId ?? string.Empty,
                ClientSecret = clientSecret,
                Token = token
            };

            TokenIntrospectionResponse introspectionResponse = await httpClient.IntrospectTokenAsync(
                introspectionRequest,
                cancellationToken);

            if (introspectionResponse.IsError || !introspectionResponse.IsActive)
            {
                if (_logger.IsEnabled(LogLevel.Error))
                {
                    _logger.LogError(
                        "Не удалось валидировать токен. Ошибка: {Error} ({ErrorDescription})",
                        introspectionResponse.Error,
                        introspectionResponse.HttpErrorReason);
                }

                return new KeycloakIntrospectionResultModel { IsActive = false };
            }

            return new KeycloakIntrospectionResultModel { IsActive = introspectionResponse.IsActive };
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Не удалось валидировать токен.");
            throw new KeycloakApiException("Не удалось валидировать токен.", exception);
        }
    }
}
