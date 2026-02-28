using WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;
using WalletPlatform.Clients.Keycloak.Models;

namespace WalletPlatform.Clients.Keycloak.Authorization.Interfaces;

/// <summary>
/// Поставщик токенов по логину и паролю (Resource Owner Password Credentials).
/// </summary>
public interface IKeycloakPasswordTokenProvider
{
    /// <summary>
    /// Запрашивает access и refresh токены по email и паролю.
    /// </summary>
    /// <param name="userName">Имя пользователя (email).</param>
    /// <param name="password">Пароль.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Токены или null при неверных учётных данных.</returns>
    Task<KeycloakTokenModel?> RequestTokensByPasswordAsync(
        string userName,
        string password,
        CancellationToken cancellationToken);
}
