using Microsoft.AspNetCore.Authentication;

namespace WalletPlatform.Shared.Contracts.Clients.Options;

/// <summary>
/// Настройки авторизации через SecurityService.
/// </summary>
public class SecurityServiceOptions : AuthenticationSchemeOptions
{
    public const string Scheme = "SecurityService";

    public string Authority { get; set; } = "";
    public string? MetadataAddress { get; set; }
    public string? Audience { get; set; }
    public string? UserRoleEndpoint { get; set; }
    public string? ValidationEndpoint { get; set; }
}
