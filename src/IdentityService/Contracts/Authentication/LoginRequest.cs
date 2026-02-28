namespace WalletPlatform.IdentityService.Contracts.Authentication;

/// <summary>
/// Тело запроса входа (логин).
/// </summary>
/// <remarks>
/// Используется в POST /login для выдачи access/refresh токенов.
/// </remarks>
public sealed record LoginRequest(string Email, string Password);
