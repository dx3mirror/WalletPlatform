using WalletPlatform.Clients.Keycloak.Authorization.Interfaces;
using WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;
using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.Clients.Keycloak.ExternalClients.Implementations;

/// <summary>
/// Фасад клиента авторизации Keycloak: валидация токена, регистрация, вход, обновление токена, выход.
/// Делегирует в отдельные провайдеры и сервисы (SOLID).
/// </summary>
public sealed class KeycloakAuthorizationApiExternalClient : IKeycloakAuthorizationApiExternalClient
{
    private readonly IKeycloakTokenIntrospectionService _tokenIntrospectionService;
    private readonly IKeycloakUserRegistrationService _userRegistrationService;
    private readonly IKeycloakPasswordTokenProvider _passwordTokenProvider;
    private readonly IKeycloakRefreshTokenProvider _refreshTokenProvider;

    public KeycloakAuthorizationApiExternalClient(
        IKeycloakTokenIntrospectionService tokenIntrospectionService,
        IKeycloakUserRegistrationService userRegistrationService,
        IKeycloakPasswordTokenProvider passwordTokenProvider,
        IKeycloakRefreshTokenProvider refreshTokenProvider)
    {
        _tokenIntrospectionService = tokenIntrospectionService;
        _userRegistrationService = userRegistrationService;
        _passwordTokenProvider = passwordTokenProvider;
        _refreshTokenProvider = refreshTokenProvider;
    }

    /// <inheritdoc />
    public Task<KeycloakIntrospectionResultModel> ValidateTokenAsync(string token, CancellationToken cancellationToken)
    {
        return _tokenIntrospectionService.IntrospectTokenAsync(token, cancellationToken);
    }

    /// <inheritdoc />
    public Task<KeycloakRegistrationResultModel?> RegisterByEmailPasswordAsync(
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
        CancellationToken cancellationToken)
    {
        return _userRegistrationService.RegisterByEmailPasswordAsync(
            email,
            password,
            firstName,
            lastName,
            nickname,
            dateOfBirth,
            sex,
            subscribe,
            patronymic,
            hasPatronymic,
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<KeycloakTokenModel?> LoginByEmailPasswordAsync(
        string email,
        string password,
        CancellationToken cancellationToken)
    {
        return _passwordTokenProvider.RequestTokensByPasswordAsync(email, password, cancellationToken);
    }

    /// <inheritdoc />
    public Task<KeycloakTokenModel> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken)
    {
        return _refreshTokenProvider.RequestTokensByRefreshTokenAsync(refreshToken, cancellationToken);
    }

    /// <inheritdoc />
    public Task ConfirmEmailAsync(string email, string code, CancellationToken cancellationToken)
    {
        // TODO: вызов Keycloak API подтверждения почты по коду.
        return Task.CompletedTask;
    }
}
