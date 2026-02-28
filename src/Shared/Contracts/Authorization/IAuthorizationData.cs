using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.Shared.Contracts.Authorization;

/// <summary>
/// Данные авторизации текущего пользователя/контекста.
/// </summary>
public interface IAuthorizationData
{
    Guid? UserId { get; }
    Guid? SessionId { get; }
    string? ClientIpAddress { get; }
    string? UserAgent { get; }
    IReadOnlyList<Role>? Roles { get; }

    /// <summary>
    /// Роли текущего пользователя в виде RoleTypes (без дублирования конвертации в валидаторах).
    /// </summary>
    IReadOnlyCollection<RoleTypes> RoleTypes { get; }
}
