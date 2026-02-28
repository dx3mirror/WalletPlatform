namespace WalletPlatform.Clients.Keycloak.Models;

/// <summary>
/// Имена атрибутов пользователя в Keycloak (UserRepresentation.Attributes).
/// Единый источник имён — не дублировать строки в коде.
/// Сохранение этих атрибутов гарантируется сервисом IKeycloakUserProfileEnsureService (политика UnmanagedAttributePolicy = ENABLED).
/// </summary>
public static class KeycloakUserAttributes
{
    /// <summary>Отчество.</summary>
    public const string Patronymic = "patronymic";

    /// <summary>Никнейм.</summary>
    public const string Nickname = "nickname";

    /// <summary>Дата рождения.</summary>
    public const string DateOfBirth = "dateOfBirth";

    /// <summary>Пол (Male / Female).</summary>
    public const string Sex = "sex";

    /// <summary>Подписка на уведомления (true / false).</summary>
    public const string Subscribe = "subscribe";

    /// <summary>Идентификатор аватара (если используется).</summary>
    public const string AvatarId = "avatarId";
}
