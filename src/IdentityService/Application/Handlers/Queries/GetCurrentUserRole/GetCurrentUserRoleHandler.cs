using WalletPlatform.IdentityService.Contracts.Users;
using WalletPlatform.Shared.Contracts.Authorization;
using WalletPlatform.Shared.Handlers.Queries;

namespace WalletPlatform.IdentityService.Application.Handlers.Queries.GetCurrentUserRole;

/// <summary>
/// Возвращает роли текущего пользователя из IAuthorizationData.
/// </summary>
public sealed class GetCurrentUserRoleHandler : IQueryHandler<GetCurrentUserRoleQuery, CurrentUserRoleResponse>
{
    private readonly IAuthorizationData _authorizationData;

    public GetCurrentUserRoleHandler(IAuthorizationData authorizationData)
    {
        _authorizationData = authorizationData;
    }

    /// <inheritdoc />
    public Task<CurrentUserRoleResponse> Handle(GetCurrentUserRoleQuery request, CancellationToken cancellationToken)
    {
        var roleNames = _authorizationData.RoleTypes
            .Select(r => r.Name ?? r.Id ?? string.Empty)
            .Where(s => !string.IsNullOrEmpty(s))
            .ToList();

        return Task.FromResult(new CurrentUserRoleResponse { RoleNames = roleNames });
    }
}
