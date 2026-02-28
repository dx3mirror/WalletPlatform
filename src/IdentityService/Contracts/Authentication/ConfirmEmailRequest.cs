namespace WalletPlatform.IdentityService.Contracts.Authentication;

/// <summary>
/// Тело запроса подтверждения email по коду.
/// </summary>
/// <remarks>
/// Код приходит пользователю по email после регистрации или запроса сброса.
/// </remarks>
public sealed record ConfirmEmailRequest(string Email, string Code);
