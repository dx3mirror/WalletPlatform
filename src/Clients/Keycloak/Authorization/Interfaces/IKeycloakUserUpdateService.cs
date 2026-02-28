using WalletPlatform.Clients.Keycloak.Models;

namespace WalletPlatform.Clients.Keycloak.Authorization.Interfaces;

/// <summary>
/// Обновление данных пользователя в Keycloak (Admin API).
/// </summary>
public interface IKeycloakUserUpdateService
{
    /// <summary>
    /// Обновляет профиль пользователя (firstName, lastName, email, атрибуты nickname, dateOfBirth, sex, subscribe, patronymic).
    /// </summary>
    Task<bool> UpdateUserAsync(Guid userId, KeycloakUserUpdateModel model, CancellationToken cancellationToken);
}
