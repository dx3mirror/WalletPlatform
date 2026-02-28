namespace WalletPlatform.Shared.Contracts.Clients.Options;

/// <summary>
/// Настройки внешнего клиента авторизации.
/// </summary>
public class ExternalClientServiceOptions
{
    public const string Scheme = "ExternalClient";

    public string BaseUrl { get; set; } = "";
    public string? ClientId { get; set; }
    public string? ClientSecret { get; set; }
    public string? SecretKey { get; set; }
    public string? ClientAudience { get; set; }
}
