using WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;
using WalletPlatform.Clients.Keycloak.Models;

namespace WalletPlatform.Clients.Keycloak.Authorization.Interfaces;

/// <summary>
/// Сервис проверки (интроспекции) access token через Keycloak.
/// </summary>
public interface IKeycloakTokenIntrospectionService
{
    /// <summary>
    /// Проверяет токен через endpoint интроспекции Keycloak.
    /// </summary>
    /// <param name="token">Access token для проверки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Результат проверки (активен ли токен).</returns>
    Task<KeycloakIntrospectionResultModel> IntrospectTokenAsync(
        string token,
        CancellationToken cancellationToken);
}
