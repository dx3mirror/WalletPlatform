namespace WalletPlatform.Clients.Keycloak.Authorization.Interfaces;

/// <summary>
/// Резолвер секрета клиента Keycloak (из конфигурации или переменных окружения).
/// </summary>
public interface IKeycloakClientSecretResolver
{
    /// <summary>
    /// Возвращает секрет клиента для операций с токенами (login, refresh, introspection).
    /// </summary>
    /// <returns>Секрет клиента.</returns>
    string ResolveClientSecret();
}
