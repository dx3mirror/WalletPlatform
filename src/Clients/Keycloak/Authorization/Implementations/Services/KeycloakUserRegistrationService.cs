using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WalletPlatform.Clients.Keycloak.Authorization.Interfaces;
using WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;
using WalletPlatform.Clients.Keycloak.Generated;
using WalletPlatform.Clients.Keycloak.Models.Exceptions;
using WalletPlatform.Shared.Contracts.Authorization;
using WalletPlatform.Shared.Contracts.Clients.Keycloak;
using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;
using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Shared.Contracts.Exceptions.Common;

namespace WalletPlatform.Clients.Keycloak.Authorization;

/// <summary>
/// Реализация сервиса регистрации пользователей в Keycloak.
/// </summary>
public sealed class KeycloakUserRegistrationService : IKeycloakUserRegistrationService
{
    private readonly IKeycloakGeneratedExternalApiClient _generatedApiClient;
    private readonly IKeycloakPasswordTokenProvider _passwordTokenProvider;
    private readonly IKeycloakUserProfileEnsureService _profileEnsureService;
    private readonly KeycloakAuthorizationOptions _options;
    private readonly ILogger<KeycloakUserRegistrationService> _logger;

    public KeycloakUserRegistrationService(
        IKeycloakGeneratedExternalApiClient generatedApiClient,
        IKeycloakPasswordTokenProvider passwordTokenProvider,
        IKeycloakUserProfileEnsureService profileEnsureService,
        IOptions<KeycloakAuthorizationOptions> options,
        ILogger<KeycloakUserRegistrationService> logger)
    {
        _generatedApiClient = generatedApiClient;
        _passwordTokenProvider = passwordTokenProvider;
        _profileEnsureService = profileEnsureService;
        _options = options.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<KeycloakRegistrationResultModel?> RegisterByEmailPasswordAsync(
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
        string realm = _options.Realm ?? throw new KeycloakApiException(
            "Realm не задан. Укажите Keycloak:Realm в конфигурации.");

        try
        {
            await _profileEnsureService.EnsureCustomAttributesAllowedAsync(realm, cancellationToken);
            await EnsureUserDoesNotExistAsync(realm, email, cancellationToken);

            UserRepresentation userRepresentation = BuildNewUserRepresentation(
                email,
                firstName,
                lastName,
                nickname,
                dateOfBirth,
                sex,
                subscribe,
                patronymic,
                hasPatronymic);
            await CreateUserInKeycloakAsync(realm, userRepresentation, email, cancellationToken);

            string userId = await ResolveCreatedUserIdAsync(realm, email, cancellationToken);
            await SetUserPasswordAsync(realm, userId, password, cancellationToken);
            await ClearRequiredActionsAndSetEmailVerifiedAsync(realm, userId, cancellationToken);

            KeycloakTokenModel? tokens = await _passwordTokenProvider.RequestTokensByPasswordAsync(
                email,
                password,
                cancellationToken);

            if (tokens == null && _logger.IsEnabled(LogLevel.Warning))
            {
                _logger.LogWarning("Регистрация прошла, но автоматический вход по email {Email} не удался.", email);
            }

            return new KeycloakRegistrationResultModel
            {
                UserId = userId,
                Tokens = tokens
            };
        }
        catch (ConflictException)
        {
            throw;
        }
        catch (KeycloakApiException)
        {
            throw;
        }
        catch (KeycloakGeneratedApiException exception)
        {
            if (_logger.IsEnabled(LogLevel.Error))
            {
                _logger.LogError(
                   exception,
                   "Ошибка Keycloak при регистрации по email {Email}. StatusCode: {StatusCode}, Response: {Response}",
                   email,
                   exception.StatusCode,
                   exception.Response);
            }

            // 502 Bad Gateway / 503 Service Unavailable — Keycloak недоступен или перегружен
            if (exception.StatusCode is 502 or 503)
            {
                throw new KeycloakApiException(
                    "Сервис авторизации временно недоступен. Проверьте, что Keycloak запущен и доступен (например, http://localhost:8090).",
                    exception);
            }

            throw new KeycloakApiException("Ошибка регистрации в Keycloak: " + exception.Message, exception);
        }
        catch (Exception exception)
        {
            if (_logger.IsEnabled(LogLevel.Error))
            {
                _logger.LogError(exception, "Неожиданная ошибка при регистрации по email {Email}.", email);
            }

            throw new KeycloakApiException("Не удалось зарегистрировать пользователя.", exception);
        }
    }

    private async Task EnsureUserDoesNotExistAsync(string realm, string email, CancellationToken cancellationToken)
    {
        ICollection<UserRepresentation>? existing = await _generatedApiClient.UsersAll3Async(
            realm,
            email: email,
            exact: true,
            max: 1,
            cancellationToken: cancellationToken);

        if (existing?.Count > 0)
        {
            if (_logger.IsEnabled(LogLevel.Warning))
            {
                _logger.LogWarning("Регистрация: пользователь с email {Email} уже существует.", email);
            }

            throw new ConflictException("Пользователь с указанным email уже зарегистрирован.");
        }
    }

    /// <summary>
    /// Собирает UserRepresentation для создания пользователя в Keycloak.
    /// Кастомные атрибуты (nickname, dateOfBirth, sex, subscribe) сохраняются в attributes.
    /// В Keycloak 20+ для их сохранения может потребоваться добавить атрибуты в User Profile realm.
    /// </summary>
    private static UserRepresentation BuildNewUserRepresentation(
        string email,
        string firstName,
        string lastName,
        string? nickname,
        string? dateOfBirth,
        SexType? sex,
        bool subscribe,
        string? patronymic,
        bool hasPatronymic)
    {
        var attributes = new Dictionary<string, ICollection<string>>(StringComparer.OrdinalIgnoreCase);
        if (hasPatronymic && !string.IsNullOrWhiteSpace(patronymic))
        {
            attributes[KeycloakUserAttributes.Patronymic] = [patronymic.Trim()];
        }
        if (!string.IsNullOrWhiteSpace(nickname))
        {
            attributes[KeycloakUserAttributes.Nickname] = [nickname.Trim()];
        }
        if (!string.IsNullOrWhiteSpace(dateOfBirth))
        {
            attributes[KeycloakUserAttributes.DateOfBirth] = [dateOfBirth.Trim()];
        }
        if (sex.HasValue)
        {
            attributes[KeycloakUserAttributes.Sex] = [sex.Value.ToString()];
        }
        attributes[KeycloakUserAttributes.Subscribe] = [subscribe ? "true" : "false"];

        return new UserRepresentation
        {
            Username = email,
            Email = email,
            EmailVerified = true,
            Enabled = true,
            FirstName = firstName?.Trim(),
            LastName = lastName?.Trim(),
            RealmRoles = [nameof(Role.Client).ToLowerInvariant()],
            RequiredActions = [],
            Attributes = attributes.Count > 0 ? attributes : null
        };
    }

    private async Task CreateUserInKeycloakAsync(
        string realm,
        UserRepresentation userRepresentation,
        string email,
        CancellationToken cancellationToken)
    {
        try
        {
            await _generatedApiClient.UsersPOSTAsync(realm, userRepresentation, cancellationToken);
        }
        catch (KeycloakGeneratedApiException exception) when (exception.StatusCode == 409)
        {
            if (_logger.IsEnabled(LogLevel.Warning))
            {
                _logger.LogWarning(exception, "Регистрация: Keycloak вернул 409 для email {Email}.", email);
            }

            throw new ConflictException("Пользователь с указанным email или именем уже существует.");
        }
    }

    private async Task<string> ResolveCreatedUserIdAsync(string realm, string email, CancellationToken cancellationToken)
    {
        ICollection<UserRepresentation>? created = await _generatedApiClient.UsersAll3Async(
            realm,
            email: email,
            exact: true,
            max: 1,
            cancellationToken: cancellationToken);

        string? userId = created?.FirstOrDefault()?.Id;
        if (string.IsNullOrEmpty(userId))
        {
            if (_logger.IsEnabled(LogLevel.Error))
            {
                _logger.LogError("Регистрация: не удалось найти созданного пользователя по email {Email}.", email);
            }

            throw new KeycloakApiException(
                "Пользователь создан, но не удалось установить пароль. Обратитесь в поддержку.");
        }

        return userId;
    }

    private async Task SetUserPasswordAsync(
        string realm,
        string userId,
        string password,
        CancellationToken cancellationToken)
    {
        CredentialRepresentation credentialRepresentation = new()
        {
            Type = "password",
            Value = password,
            Temporary = false
        };

        await _generatedApiClient.ResetPasswordAsync(realm, userId, credentialRepresentation, cancellationToken);
    }

    private async Task ClearRequiredActionsAndSetEmailVerifiedAsync(
        string realm,
        string userId,
        CancellationToken cancellationToken)
    {
        Generated.UserRepresentation? userRepresentationToUpdate = await _generatedApiClient.UsersGET2Async(
            realm,
            userId,
            cancellationToken: cancellationToken);

        if (userRepresentationToUpdate != null)
        {
            userRepresentationToUpdate.RequiredActions = [];
            userRepresentationToUpdate.EmailVerified = false;
            await _generatedApiClient.UsersPUTAsync(realm, userId, userRepresentationToUpdate, cancellationToken);
        }
    }
}
