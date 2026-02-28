using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;
using WalletPlatform.Shared.Contracts.Utilities.Helpers.Access;

namespace WalletPlatform.Shared.Contracts.Authorization;

/// <summary>
/// Реализация данных авторизации.
/// </summary>
public class AuthorizationData : IAuthorizationData
{
    public Guid? UserId { get; }
    public Guid? SessionId { get; }
    public string? ClientIpAddress { get; }
    public string? UserAgent { get; }
    public IReadOnlyList<Role>? Roles { get; set; }

    /// <inheritdoc />
    public IReadOnlyCollection<RoleTypes> RoleTypes =>
        Roles?.Select(r => RoleTypeHelper.GetRole(r.ToString())).ToList() ?? [];

    public AuthorizationData() { }

    public AuthorizationData(Guid userId, Guid sessionId, string? clientIpAddress, string? userAgent)
    {
        UserId = userId;
        SessionId = sessionId;
        ClientIpAddress = clientIpAddress;
        UserAgent = userAgent;
    }
}
