using WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;
using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.IdentityService.Application.AppServices.Interfaces;
using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.IdentityService.Application.AppServices.Implementations;

/// <summary>
/// Реализация сервиса аутентификации через Keycloak.
/// </summary>
public sealed class IdentityAuthenticationService : IIdentityAuthenticationService
{
    private readonly IKeycloakAuthorizationApiExternalClient _keycloakClient;

    public IdentityAuthenticationService(IKeycloakAuthorizationApiExternalClient keycloakClient)
    {
        _keycloakClient = keycloakClient;
    }

    /// <inheritdoc />
    public Task<KeycloakIntrospectionResultModel> ValidateTokenAsync(string token, CancellationToken cancellationToken)
    {
        return _keycloakClient.ValidateTokenAsync(token, cancellationToken);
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
        return _keycloakClient.RegisterByEmailPasswordAsync(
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
    public Task<KeycloakTokenModel?> LoginByEmailPasswordAsync(string email, string password, CancellationToken cancellationToken)
    {
        return _keycloakClient.LoginByEmailPasswordAsync(email, password, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<KeycloakTokenModel?> RefreshTokenAsync(string? refreshToken, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(refreshToken))
        {
            return null;
        }
        try
        {
            return await _keycloakClient.RefreshTokenAsync(refreshToken, cancellationToken);
        }
        catch
        {
            return null;
        }
    }

    /// <inheritdoc />
    public Task ConfirmEmailAsync(string email, string code, CancellationToken cancellationToken)
        => _keycloakClient.ConfirmEmailAsync(email, code, cancellationToken);
}
