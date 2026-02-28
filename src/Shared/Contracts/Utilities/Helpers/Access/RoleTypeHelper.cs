using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.Shared.Contracts.Utilities.Helpers.Access;

/// <summary>
/// Вспомогательный класс для работы с типами ролей.
/// </summary>
public static class RoleTypeHelper
{
    private const string AccessDeniedErrorTemplate = "Операция '{0}' доступна только пользователю с ролями: {1}.";

    public static RoleTypes GetRole(string roleValue)
    {
        return new RoleTypes { Name = roleValue, Id = roleValue };
    }

    /// <summary>
    /// Текст ошибки при отказе в доступе.
    /// </summary>
    public static string GetAccessDeniedErrorText(string operation, IEnumerable<RoleTypes> roles)
    {
        var roleNames = string.Join(", ", roles.Select(r => r.Name ?? r.Id ?? ""));
        return string.Format(AccessDeniedErrorTemplate, operation, roleNames);
    }
}
