using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;

/// <summary>
/// Внешний клиент API Keycloak для авторизации.
/// </summary>
public interface IKeycloakAuthorizationApiExternalClient
{
    Task<KeycloakIntrospectionResultModel> ValidateTokenAsync(string token, CancellationToken cancellationToken);

    /// <summary>Регистрация по почте и паролю с данными профиля.</summary>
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

    /// <summary>Вход по почте и паролю.</summary>
    Task<KeycloakTokenModel?> LoginByEmailPasswordAsync(string email, string password, CancellationToken cancellationToken);

    /// <summary>Обновление токенов по refresh token.</summary>
    Task<KeycloakTokenModel> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken);

    /// <summary>Подтверждение почты (по коду из письма).</summary>
    Task ConfirmEmailAsync(string email, string code, CancellationToken cancellationToken);
}
