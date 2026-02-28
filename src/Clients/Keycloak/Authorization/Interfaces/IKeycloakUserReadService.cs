using WalletPlatform.Clients.Keycloak.Models;

namespace WalletPlatform.Clients.Keycloak.Authorization.Interfaces;

/// <summary>
/// Чтение данных пользователя из Keycloak по Id.
/// </summary>
public interface IKeycloakUserReadService
{
    /// <summary>
    /// Возвращает единую read-модель пользователя по идентификатору или null, если не найден.
    /// </summary>
    Task<KeycloakUserReadModel?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
}
