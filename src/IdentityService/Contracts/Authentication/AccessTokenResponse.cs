namespace WalletPlatform.IdentityService.Contracts.Authentication;

/// <summary>
/// Ответ с access token (login, register, refresh).
/// </summary>
/// <remarks>
/// Refresh token при cookie-based auth возвращается в HTTP-only cookie, не в теле.
/// </remarks>
public sealed record AccessTokenResponse(string AccessToken);
