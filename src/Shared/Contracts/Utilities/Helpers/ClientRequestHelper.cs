using System.Net;
using Microsoft.AspNetCore.Http;
using WalletPlatform.Shared.Contracts.Authorization;

namespace WalletPlatform.Shared.Contracts.Utilities.Helpers;

/// <summary>
/// Вспомогательные методы для работы с HTTP-запросом клиента.
/// </summary>
public static class ClientRequestHelper
{
    private const string ForwardedForHeader = "X-Forwarded-For";
    private const string RealIpHeader = "X-Real-IP";

    /// <summary>
    /// Возвращает исходный IP клиента с учётом прокси (X-Forwarded-For, X-Real-IP).
    /// </summary>
    public static IPAddress? GetOriginalIp(HttpRequest request)
    {
        if (request.Headers.TryGetValue(ForwardedForHeader, out var forwardedFor) && !string.IsNullOrEmpty(forwardedFor))
        {
            var first = forwardedFor.FirstOrDefault()?.Split(',').Select(s => s.Trim()).FirstOrDefault();
            if (!string.IsNullOrEmpty(first) && IPAddress.TryParse(first, out var ip))
                return ip;
        }

        if (request.Headers.TryGetValue(RealIpHeader, out var realIp) && !string.IsNullOrEmpty(realIp) && IPAddress.TryParse(realIp, out var rip))
            return rip;

        return request.HttpContext.Connection.RemoteIpAddress;
    }

    /// <summary>
    /// Возвращает значение заголовка User-Agent.
    /// </summary>
    public static string? GetUserAgentHeader(HttpRequest request)
    {
        return request.Headers["User-Agent"].FirstOrDefault();
    }

    /// <summary>
    /// Возвращает роли из ClaimsPrincipal.
    /// </summary>
    public static IReadOnlyList<Role> GetRoles(System.Security.Claims.ClaimsPrincipal user)
    {
        return user.Claims
            .Where(c => c.Type == System.Security.Claims.ClaimTypes.Role || c.Type == "role")
            .Select(c => Enum.TryParse<Role>(c.Value, ignoreCase: true, out var role) ? role : (Role?)null)
            .Where(r => r.HasValue)
            .Select(r => r!.Value)
            .ToList();
    }
}
