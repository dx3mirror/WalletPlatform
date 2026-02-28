using WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;
using WalletPlatform.Clients.Keycloak.Models;

namespace WalletPlatform.Clients.Keycloak.Authorization.Interfaces;

/// <summary>
/// Поставщик токенов по refresh token.
/// </summary>
public interface IKeycloakRefreshTokenProvider
{
    /// <summary>
    /// Запрашивает новые access и refresh токены по refresh token.
    /// </summary>
    /// <param name="refreshToken">Refresh token.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Новые токены.</returns>
    /// <exception cref="Shared.Contracts.Exceptions.Common.AccessDeniedException">Refresh token невалиден или истёк.</exception>
    Task<KeycloakTokenModel> RequestTokensByRefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken);
}
