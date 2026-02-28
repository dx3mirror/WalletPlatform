using WalletPlatform.Clients.Keycloak.Authorization.Interfaces;
using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.IdentityService.Application.AppServices.Interfaces;
using WalletPlatform.IdentityService.Contracts.Users;

namespace WalletPlatform.IdentityService.Application.AppServices.Implementations;

/// <summary>
/// Обновление данных пользователя через Keycloak Admin API.
/// </summary>
public sealed class IdentityUserUpdateService : IIdentityUserUpdateService
{
    private readonly IKeycloakUserUpdateService _keycloakUserUpdateService;

    public IdentityUserUpdateService(IKeycloakUserUpdateService keycloakUserUpdateService)
    {
        _keycloakUserUpdateService = keycloakUserUpdateService;
    }

    /// <inheritdoc />
    public Task<bool> UpdateCurrentUserAsync(Guid userId, UpdateCurrentUserRequest request, CancellationToken cancellationToken)
    {
        var model = new KeycloakUserUpdateModel
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Patronymic = request.Patronymic,
            HasPatronymic = request.HasPatronymic,
            Nickname = request.Nickname,
            DateOfBirth = request.DateOfBirth,
            Sex = request.Sex,
            Subscribe = request.Subscribe
        };
        return _keycloakUserUpdateService.UpdateUserAsync(userId, model, cancellationToken);
    }
}
