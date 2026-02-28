using WalletPlatform.Shared.Contracts.Authorization;

namespace WalletPlatform.Shared.Contracts.Clients.Keycloak;

/// <summary>
/// Внешний клиент API пользователей Keycloak.
/// </summary>
public interface IKeycloakUserApiExternalClient
{
    Task<IReadOnlyCollection<Role>> GetCachedUserRolesAsync(Guid userId, CancellationToken cancellationToken);
}
