using WalletPlatform.IdentityService.Contracts.Users;
using WalletPlatform.Shared.Handlers.Commands;

namespace WalletPlatform.IdentityService.Application.Handlers.Commands.UpdateCurrentUser;

/// <summary>
/// Команда обновления данных текущего пользователя (профиль).
/// </summary>
public sealed record UpdateCurrentUserCommand(UpdateCurrentUserRequest Request) : ICommand<bool>;
