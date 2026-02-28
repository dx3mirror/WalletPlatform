using System.Security.Claims;

namespace WalletPlatform.Shared.Contracts.Utilities.Helpers.Access;

/// <summary>
/// Вспомогательные методы для проверки доступа.
/// </summary>
public static class AccessHelper
{
    public static bool HasRole(ClaimsPrincipal user, string role) => user?.IsInRole(role) ?? false;
}
