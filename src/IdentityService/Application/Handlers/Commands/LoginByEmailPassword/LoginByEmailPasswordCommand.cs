using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Shared.Handlers.Commands;

namespace WalletPlatform.IdentityService.Application.Handlers.Commands.LoginByEmailPassword;

/// <summary>
/// Команда входа по email и паролю.
/// </summary>
public sealed record LoginByEmailPasswordCommand(string Email, string Password) : ICommand<KeycloakTokenModel?>;
