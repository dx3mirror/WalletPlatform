using WalletPlatform.Clients.Keycloak.Authorization.Interfaces;
using WalletPlatform.IdentityService.Application.AppServices.Interfaces;
using WalletPlatform.IdentityService.Contracts.Users;

namespace WalletPlatform.IdentityService.Application.AppServices.Implementations;

/// <summary>
/// Чтение данных пользователя через Keycloak (доступ только через сервисы приложения).
/// </summary>
public sealed class IdentityUserReadService : IIdentityUserReadService
{
    private readonly IKeycloakUserReadService _keycloakUserReadService;

    public IdentityUserReadService(IKeycloakUserReadService keycloakUserReadService)
    {
        _keycloakUserReadService = keycloakUserReadService;
    }

    /// <inheritdoc />
    public async Task<UserProfileDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await _keycloakUserReadService.GetUserByIdAsync(userId, cancellationToken);
        if (profile == null)
        {
            return null;
        }

        return new UserProfileDto
        {
            UserId = profile.UserId,
            Email = profile.Email,
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            Patronymic = profile.Patronymic,
            HasPatronymic = profile.HasPatronymic,
            RoleName = profile.RoleName,
            Nickname = profile.Nickname,
            DateOfBirth = profile.DateOfBirth,
            Sex = profile.Sex,
            Subscribe = profile.Subscribe
        };
    }
}
