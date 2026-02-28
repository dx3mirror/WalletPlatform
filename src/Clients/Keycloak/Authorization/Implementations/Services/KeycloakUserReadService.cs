using Microsoft.Extensions.Options;
using WalletPlatform.Clients.Keycloak.Authorization.Interfaces;
using WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;
using WalletPlatform.Clients.Keycloak.Generated;
using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Clients.Keycloak.Models.Exceptions;
using WalletPlatform.Shared.Contracts.Clients.Keycloak;
using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.Clients.Keycloak.Authorization.Implementations.Services;

/// <summary>
/// Чтение профиля пользователя из Keycloak по Id (Admin API).
/// </summary>
public sealed class KeycloakUserReadService : IKeycloakUserReadService
{
    private readonly IKeycloakGeneratedExternalApiClient _generatedApiClient;
    private readonly KeycloakAuthorizationOptions _options;

    public KeycloakUserReadService(
        IKeycloakGeneratedExternalApiClient generatedApiClient,
        IOptions<KeycloakAuthorizationOptions> options)
    {
        _generatedApiClient = generatedApiClient;
        _options = options.Value;
    }

    /// <inheritdoc />
    public async Task<KeycloakUserReadModel?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        string realm = _options.Realm ?? throw new KeycloakApiException(
            "Realm не задан. Укажите Keycloak:Realm в конфигурации.");

        try
        {
            UserRepresentation? user = await _generatedApiClient.UsersGET2Async(
                realm,
                userId.ToString(),
                userProfileMetadata: null,
                cancellationToken);

            if (user == null)
                return null;

            string? patronymic = GetFirstAttribute(user, KeycloakUserAttributes.Patronymic);
            string? nickname = GetFirstAttribute(user, KeycloakUserAttributes.Nickname);
            string? dateOfBirth = GetFirstAttribute(user, KeycloakUserAttributes.DateOfBirth);
            SexType? sex = ParseSex(GetFirstAttribute(user, KeycloakUserAttributes.Sex));
            bool subscribe = GetFirstAttribute(user, KeycloakUserAttributes.Subscribe) is "true";

            string? roleName = user.RealmRoles?.FirstOrDefault();

            return new KeycloakUserReadModel
            {
                UserId = userId,
                Email = user.Email ?? string.Empty,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                Patronymic = patronymic,
                HasPatronymic = !string.IsNullOrEmpty(patronymic),
                RoleName = roleName,
                Nickname = nickname,
                DateOfBirth = dateOfBirth,
                Sex = sex,
                Subscribe = subscribe
            };
        }
        catch (KeycloakGeneratedApiException ex) when (ex.StatusCode == 404)
        {
            return null;
        }
    }

    private static string? GetFirstAttribute(Generated.UserRepresentation? user, string key)
    {
        if (user?.Attributes == null || user.Attributes.Count == 0)
            return null;
        if (user.Attributes.TryGetValue(key, out var values))
            return values?.FirstOrDefault();
        var pair = user.Attributes.FirstOrDefault(p =>
            string.Equals(p.Key, key, StringComparison.OrdinalIgnoreCase));
        return pair.Value?.FirstOrDefault();
    }

    private static SexType? ParseSex(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return null;
        return value.Trim().Equals("Female", StringComparison.OrdinalIgnoreCase)
            ? SexType.Female
            : value.Trim().Equals("Male", StringComparison.OrdinalIgnoreCase)
                ? SexType.Male
                : null;
    }
}
