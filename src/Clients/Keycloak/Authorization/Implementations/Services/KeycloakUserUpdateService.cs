using Microsoft.Extensions.Options;
using WalletPlatform.Clients.Keycloak.Authorization.Interfaces;
using WalletPlatform.Clients.Keycloak.Generated;
using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Clients.Keycloak.Models.Exceptions;
using WalletPlatform.Shared.Contracts.Clients.Keycloak;

namespace WalletPlatform.Clients.Keycloak.Authorization.Implementations.Services;

/// <summary>
/// Обновляет пользователя в Keycloak через Admin API: GET текущего представления, применение полей и атрибутов из модели, PUT.
/// </summary>
public sealed class KeycloakUserUpdateService : IKeycloakUserUpdateService
{
    private readonly IKeycloakGeneratedExternalApiClient _generatedApiClient;
    private readonly IKeycloakUserProfileEnsureService _profileEnsureService;
    private readonly KeycloakAuthorizationOptions _options;

    public KeycloakUserUpdateService(
        IKeycloakGeneratedExternalApiClient generatedApiClient,
        IKeycloakUserProfileEnsureService profileEnsureService,
        IOptions<KeycloakAuthorizationOptions> options)
    {
        _generatedApiClient = generatedApiClient;
        _profileEnsureService = profileEnsureService;
        _options = options.Value;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateUserAsync(Guid userId, KeycloakUserUpdateModel model, CancellationToken cancellationToken)
    {
        string realm = _options.Realm ?? throw new KeycloakApiException(
            "Realm не задан. Укажите Keycloak:Realm в конфигурации.");

        try
        {
            await _profileEnsureService.EnsureCustomAttributesAllowedAsync(realm, cancellationToken);

            UserRepresentation? user = await _generatedApiClient.UsersGET2Async(
                realm,
                userId.ToString(),
                userProfileMetadata: null,
                cancellationToken);

            if (user == null)
            {
                return false;
            }

            ApplyModelToUser(user, model);
            await _generatedApiClient.UsersPUTAsync(realm, userId.ToString(), user, cancellationToken);
            return true;
        }
        catch (KeycloakGeneratedApiException ex) when (ex.StatusCode == 404)
        {
            return false;
        }
    }

    /// <summary>
    /// Записывает в UserRepresentation поля и атрибуты из модели (firstName, lastName, nickname, dateOfBirth, sex, subscribe, patronymic). Email не меняется.
    /// </summary>
    private static void ApplyModelToUser(UserRepresentation user, KeycloakUserUpdateModel model)
    {
        user.FirstName = model.FirstName?.Trim();
        user.LastName = model.LastName?.Trim();

        var attributes = user.Attributes != null
            ? new Dictionary<string, ICollection<string>>(user.Attributes, StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, ICollection<string>>(StringComparer.OrdinalIgnoreCase);

        if (!string.IsNullOrWhiteSpace(model.Nickname))
        {
            attributes[KeycloakUserAttributes.Nickname] = [model.Nickname.Trim()];
        }
        else
        {
            attributes.Remove(KeycloakUserAttributes.Nickname);
        }

        if (!string.IsNullOrWhiteSpace(model.DateOfBirth))
        {
            attributes[KeycloakUserAttributes.DateOfBirth] = [model.DateOfBirth.Trim()];
        }
        else
        {
            attributes.Remove(KeycloakUserAttributes.DateOfBirth);
        }

        if (model.Sex.HasValue)
        {
            attributes[KeycloakUserAttributes.Sex] = [model.Sex.Value.ToString()];
        }
        else
        {
            attributes.Remove(KeycloakUserAttributes.Sex);
        }

        attributes[KeycloakUserAttributes.Subscribe] = [model.Subscribe ? "true" : "false"];

        if (model.HasPatronymic && !string.IsNullOrWhiteSpace(model.Patronymic))
        {
            attributes[KeycloakUserAttributes.Patronymic] = [model.Patronymic.Trim()];
        }
        else
        {
            attributes.Remove(KeycloakUserAttributes.Patronymic);
        }

        user.Attributes = attributes;
    }
}
