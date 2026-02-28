using MediatR;
using WalletPlatform.IdentityService.Contracts.Users;
using WalletPlatform.Shared.Handlers.Queries;

namespace WalletPlatform.IdentityService.Application.Handlers.Queries.GetCurrentUserRole;

/// <summary>
/// Запрос роли текущего пользователя (данные из IAuthorizationData). Request пустой.
/// </summary>
public sealed record GetCurrentUserRoleQuery : IQuery<CurrentUserRoleResponse>;
