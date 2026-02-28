namespace WalletPlatform.Clients.Keycloak.Authorization.Interfaces;

/// <summary>
/// Гарантирует, что в realm разрешено сохранение кастомных атрибутов пользователя (patronymic, nickname, dateOfBirth, sex, subscribe).
/// Вызов перед регистрацией и обновлением пользователя обеспечивает сохранение этих полей в Keycloak.
/// </summary>
public interface IKeycloakUserProfileEnsureService
{
    /// <summary>
    /// Устанавливает в User Profile realm политику UnmanagedAttributePolicy = ENABLED (если ещё не установлена),
    /// чтобы кастомные атрибуты гарантированно сохранялись. Выполняется один раз на realm за жизненный цикл процесса.
    /// </summary>
    Task EnsureCustomAttributesAllowedAsync(string realm, CancellationToken cancellationToken);
}
