using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.Clients.Keycloak.Models;

/// <summary>
/// Данные для обновления пользователя в Keycloak (профиль, без аватара).
/// </summary>
public sealed class KeycloakUserUpdateModel
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? Patronymic { get; init; }
    public bool HasPatronymic { get; init; }
    public string? Nickname { get; init; }
    public string? DateOfBirth { get; init; }
    public SexType? Sex { get; init; }
    public bool Subscribe { get; init; }
}
