using WalletPlatform.IdentityService.Contracts.Users;

namespace WalletPlatform.IdentityService.Application.AppServices.Interfaces;

/// <summary>
/// Сервис обновления данных пользователя (делегирует в Keycloak).
/// </summary>
public interface IIdentityUserUpdateService
{
    /// <summary>
    /// Обновляет профиль пользователя по Id (firstName, lastName, nickname, dateOfBirth, sex, subscribe, patronymic). Email не меняется.
    /// </summary>
    Task<bool> UpdateCurrentUserAsync(Guid userId, UpdateCurrentUserRequest request, CancellationToken cancellationToken);
}
