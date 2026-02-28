using WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;
using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.Clients.Keycloak.Authorization.Interfaces;

/// <summary>
/// Сервис регистрации пользователей в Keycloak (создание пользователя, установка пароля, снятие required actions).
/// </summary>
public interface IKeycloakUserRegistrationService
{
    /// <summary>
    /// Регистрирует пользователя по email и паролю с данными профиля; при необходимости возвращает токены после входа.
    /// </summary>
    Task<KeycloakRegistrationResultModel?> RegisterByEmailPasswordAsync(
        string email,
        string password,
        string firstName,
        string lastName,
        string? nickname,
        string? dateOfBirth,
        SexType? sex,
        bool subscribe,
        string? patronymic,
        bool hasPatronymic,
        CancellationToken cancellationToken);
}
