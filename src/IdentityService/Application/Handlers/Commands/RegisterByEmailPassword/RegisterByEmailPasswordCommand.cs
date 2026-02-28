using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;
using WalletPlatform.Shared.Handlers.Commands;

namespace WalletPlatform.IdentityService.Application.Handlers.Commands.RegisterByEmailPassword;

/// <summary>
/// Команда регистрации по email и паролю с данными профиля.
/// </summary>
public sealed record RegisterByEmailPasswordCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? Nickname,
    string? DateOfBirth,
    SexType? Sex,
    bool Subscribe,
    string? Patronymic,
    bool HasPatronymic) : ICommand<KeycloakTokenModel?>;
