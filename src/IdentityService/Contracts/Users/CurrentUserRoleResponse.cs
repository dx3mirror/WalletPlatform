namespace WalletPlatform.IdentityService.Contracts.Users;

/// <summary>
/// Ответ: роли текущего пользователя (из IAuthorizationData).
/// </summary>
public sealed record CurrentUserRoleResponse
{
    /// <summary>Наименования ролей текущего пользователя.</summary>
    public IReadOnlyList<string> RoleNames { get; init; } = [];
}
