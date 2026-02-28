using Microsoft.AspNetCore.Http;

namespace WalletPlatform.Shared.Contracts.Utilities.Helpers;

/// <summary>
/// Хелпер для установки и очистки cookie авторизации (refresh/access token).
/// По образцу IdentifyController: refresh в HTTP-only cookie, обновление по cookie.
/// </summary>
public static class CookieHelper
{
    public const string RefreshTokenCookieName = "refresh_token";
    public const string AccessTokenCookieName = "access_token";

    private const string CookiePath = "/";

    /// <summary>Устанавливает refresh token в cookie.</summary>
    public static void SetRefreshTokenCookie(string? value, IResponseCookies cookies, string? domain = null)
    {
        SetCookie(RefreshTokenCookieName, value, cookies, domain);
    }

    /// <summary>Устанавливает access token в cookie.</summary>
    public static void SetAccessTokenCookie(string? value, IResponseCookies cookies, string? domain = null)
    {
        SetCookie(AccessTokenCookieName, value, cookies, domain);
    }

    /// <summary>Удаляет cookie по имени.</summary>
    public static void ClearCookie(string name, IResponseCookies cookies, string? domain = null)
    {
        var opts = new CookieOptions
        {
            Path = CookiePath,
            Expires = DateTimeOffset.UnixEpoch,
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Strict,
        };
        if (!string.IsNullOrEmpty(domain))
        {
            opts.Domain = domain;
        }
        cookies.Delete(name, opts);
    }

    private static void SetCookie(string name, string? value, IResponseCookies cookies, string? domain)
    {
        var opts = new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Strict,
            Path = CookiePath,
            MaxAge = TimeSpan.FromDays(30),
        };
        if (!string.IsNullOrEmpty(domain))
        {
            opts.Domain = domain;
        }
        cookies.Append(name, value ?? string.Empty, opts);
    }
}
