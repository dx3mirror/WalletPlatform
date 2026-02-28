namespace WalletPlatform.Shared.Contracts.Clients.Keycloak;

/// <summary>
/// Настройки авторизации Keycloak.
/// </summary>
public class KeycloakAuthorizationOptions
{
    /// <summary>Имя схемы аутентификации.</summary>
    public const string Scheme = "Keycloak";

    /// <summary>Путь к секции авторизации в конфигурации (Features:Authorization:Sections).</summary>
    public const string AuthorizationSectionsConfigPath = "Features:Authorization:Sections";

    /// <summary>Переменная окружения для секрета Admin API клиента Keycloak.</summary>
    public const string ApiClientSecretEnvironmentVariable = "WALLETPLATFORM_KEYCLOAK_API_CLIENT_SECRET";
    public string Authority { get; set; } = "";
    public string? Audience { get; set; }
    public string? ClientId { get; set; }
    public bool RequireHttpsMetadata { get; set; } = true;
    public string? MetadataAddress { get; set; }
    public string? ClientSecret { get; set; }
    public string? Realm { get; set; }
    public string? ApiAdminBaseUrl { get; set; }
    public string? ApiClientId { get; set; }
    public string? ApiClientSecret { get; set; }
    public string? ClientUuid { get; set; }
}
