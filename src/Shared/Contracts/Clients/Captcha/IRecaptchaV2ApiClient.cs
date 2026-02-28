namespace WalletPlatform.Shared.Contracts.Clients.Captcha;

/// <summary>
/// Клиент API reCAPTCHA v2 для проверки токена.
/// </summary>
public interface IRecaptchaV2ApiClient
{
    /// <summary>
    /// Проверяет токен капчи.
    /// </summary>
    Task VerifyAsync(string token, CancellationToken cancellationToken);
}
