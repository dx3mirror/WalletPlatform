using WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;
using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.IdentityService.Application.AppServices.Interfaces;

/// <summary>
/// Сервис аутентификации IdentityService (делегирует в Keycloak).
/// </summary>
public interface IIdentityAuthenticationService
{
    /// <summary>Валидация токена через Keycloak introspection.</summary>
    Task<KeycloakIntrospectionResultModel> ValidateTokenAsync(string token, CancellationToken cancellationToken);

    /// <summary>Регистрация по email и паролю с данными профиля; возвращает UserId и токены.</summary>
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

    /// <summary>Вход по email и паролю.</summary>
    Task<KeycloakTokenModel?> LoginByEmailPasswordAsync(string email, string password, CancellationToken cancellationToken);

    /// <summary>Обновление токенов по refresh token.</summary>
    Task<KeycloakTokenModel?> RefreshTokenAsync(string? refreshToken, CancellationToken cancellationToken);

    /// <summary>Подтверждение email по коду из письма.</summary>
    Task ConfirmEmailAsync(string email, string code, CancellationToken cancellationToken);
}
