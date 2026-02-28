using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using WalletPlatform.Clients.Keycloak.Authorization.Interfaces;
using WalletPlatform.Clients.Keycloak.Generated;

namespace WalletPlatform.Clients.Keycloak.Authorization.Implementations.Services;

/// <summary>
/// Гарантирует сохранение кастомных атрибутов в Keycloak: при первом обращении к realm
/// выставляет в User Profile политику UnmanagedAttributePolicy = ENABLED.
/// </summary>
public sealed class KeycloakUserProfileEnsureService : IKeycloakUserProfileEnsureService
{
    private static readonly ConcurrentDictionary<string, bool> EnsuredRealms = new(StringComparer.OrdinalIgnoreCase);

    private readonly IKeycloakGeneratedExternalApiClient _generatedApiClient;
    private readonly ILogger<KeycloakUserProfileEnsureService> _logger;

    public KeycloakUserProfileEnsureService(
        IKeycloakGeneratedExternalApiClient generatedApiClient,
        ILogger<KeycloakUserProfileEnsureService> logger)
    {
        _generatedApiClient = generatedApiClient;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task EnsureCustomAttributesAllowedAsync(string realm, CancellationToken cancellationToken)
    {
        if (EnsuredRealms.ContainsKey(realm))
        {
            return;
        }

        await EnsureInternalAsync(realm, cancellationToken);
        EnsuredRealms[realm] = true;
    }

    private async Task EnsureInternalAsync(string realm, CancellationToken cancellationToken)
    {
        try
        {
            UPConfig? config = await _generatedApiClient.ProfileGETAsync(realm, cancellationToken);
            if (config == null)
            {
                if (_logger.IsEnabled(LogLevel.Warning))
                {
                    _logger.LogWarning("Keycloak User Profile для realm {Realm} не получен, кастомные атрибуты могут не сохраняться.", realm);
                }
                return;
            }

            if (config.UnmanagedAttributePolicy == UnmanagedAttributePolicy.ENABLED)
            {
                return;
            }

            config.UnmanagedAttributePolicy = UnmanagedAttributePolicy.ENABLED;
            await _generatedApiClient.ProfilePUTAsync(realm, config, cancellationToken);

            if (_logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug("Для realm {Realm} установлена политика UnmanagedAttributePolicy = ENABLED.", realm);
            }
        }
        catch (KeycloakGeneratedApiException ex)
        {
            if (_logger.IsEnabled(LogLevel.Warning))
            {
                _logger.LogWarning(ex, "Не удалось настроить User Profile для realm {Realm}. Кастомные атрибуты могут не сохраняться. StatusCode: {StatusCode}", realm, ex.StatusCode);
            }
        }
    }
}
