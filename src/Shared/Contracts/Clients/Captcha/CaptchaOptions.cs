namespace WalletPlatform.Shared.Contracts.Clients.Captcha;

/// <summary>
/// Настройки капчи.
/// </summary>
public class CaptchaOptions
{
    public string ApiUrl { get; set; } = "";
    public string? SecretKey { get; set; }
}
