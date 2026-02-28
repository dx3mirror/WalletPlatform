using Microsoft.AspNetCore.Authentication;

namespace WalletPlatform.Shared.Contracts.Options;

/// <summary>
/// Настройки аутентификации через доверенные сети.
/// </summary>
public class TrustedNetworkOptions : AuthenticationSchemeOptions
{
    public const string Scheme = "TrustedNetwork";
    public const string Service = "TrustedNetworkService";
    public const string System = "TrustedNetworkSystem";

    /// <summary>
    /// Список доверенных сетей (CIDR или IP).
    /// </summary>
    public string[] TrustedNetworks { get; set; } = [];
}
