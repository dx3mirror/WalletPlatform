namespace WalletPlatform.Clients.Keycloak.Models;

/// <summary>
/// Результат регистрации пользователя в Keycloak: идентификатор и токены.
/// </summary>
/// <remarks>
/// UserId возвращается из Keycloak (Id пользователя в реалме); токены — при успешном автоматическом входе.
/// </remarks>
public sealed class KeycloakRegistrationResultModel
{
    /// <summary>
    /// Идентификатор созданного пользователя в Keycloak (GUID строка).
    /// </summary>
    public string UserId { get; init; } = string.Empty;

    /// <summary>
    /// Токены доступа и обновления после регистрации, или null, если автоматический вход не удался.
    /// </summary>
    public KeycloakTokenModel? Tokens { get; init; }
}
