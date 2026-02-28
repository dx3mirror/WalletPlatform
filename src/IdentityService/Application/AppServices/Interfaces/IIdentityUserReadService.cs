using WalletPlatform.IdentityService.Contracts.Users;

namespace WalletPlatform.IdentityService.Application.AppServices.Interfaces;

/// <summary>
/// Сервис чтения данных пользователя (делегирует в Keycloak через клиент).
/// </summary>
public interface IIdentityUserReadService
{
    /// <summary>
    /// Возвращает профиль пользователя по Id или null, если не найден.
    /// </summary>
    Task<UserProfileDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
}
