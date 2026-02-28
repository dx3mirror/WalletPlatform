using IdentityModel.Client;

namespace WalletPlatform.Clients.Keycloak.Authorization.Interfaces;

/// <summary>
/// Поставщик документа обнаружения OpenID Connect для Keycloak (метаданные, endpoints).
/// </summary>
public interface IKeycloakDiscoveryDocumentProvider
{
    /// <summary>
    /// Получает документ обнаружения по настроенному адресу (MetadataAddress / Authority).
    /// </summary>
    /// <param name="httpClient">HTTP-клиент для запроса.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Ответ с документом обнаружения (TokenEndpoint, IntrospectionEndpoint и т.д.).</returns>
    Task<DiscoveryDocumentResponse> GetDiscoveryDocumentAsync(
        HttpClient httpClient,
        CancellationToken cancellationToken);
}
