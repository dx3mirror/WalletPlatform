namespace WalletPlatform.IdentityService.Contracts.Authentication;

/// <summary>
/// Тело запроса проверки токена (интроспекция).
/// </summary>
/// <remarks>
/// Токен передаётся в теле; используется для валидации access token через Keycloak.
/// </remarks>
public sealed record ValidateTokenRequest(string Token);
