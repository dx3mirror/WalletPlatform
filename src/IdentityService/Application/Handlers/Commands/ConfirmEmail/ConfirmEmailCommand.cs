using WalletPlatform.Shared.Handlers.Commands;

namespace WalletPlatform.IdentityService.Application.Handlers.Commands.ConfirmEmail;

/// <summary>
/// Команда подтверждения email по коду из письма.
/// </summary>
public sealed record ConfirmEmailCommand(string Email, string Code) : ICommand;
