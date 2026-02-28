using WalletPlatform.Shared.Contracts.Authorization;
using WalletPlatform.Shared.Contracts.Clients.Keycloak;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WalletPlatform.Clients.Keycloak.ExternalClients.Implementations;

/// <summary>
/// Клиент API пользователей Keycloak (роли из кэша; полный API пользователей пока не реализован).
/// </summary>
public class KeycloakUserApiExternalClient : IKeycloakUserApiExternalClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IDistributedCache? _cache;
    private readonly KeycloakAuthorizationOptions _options;
    private readonly ILogger<KeycloakUserApiExternalClient> _logger;
    private static readonly TimeSpan CacheRolesTtl = TimeSpan.FromMinutes(5);
    private const string CacheKeyPrefix = "Keycloak:UserRoles:";

    public KeycloakUserApiExternalClient(
        IOptions<KeycloakAuthorizationOptions> options,
        IHttpClientFactory httpClientFactory,
        ILogger<KeycloakUserApiExternalClient> logger,
        IDistributedCache? cache = null)
    {
        _options = options.Value;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _cache = cache;
    }

    private static readonly JsonSerializerOptions RoleJsonOptions = new()
    {
        Converters = { new JsonStringEnumConverter() }
    };

    /// <inheritdoc />
    public async Task<IReadOnlyCollection<Role>> GetCachedUserRolesAsync(Guid userId, CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeyPrefix + userId;
        if (_cache != null)
        {
            try
            {
                var cached = await _cache.GetStringAsync(cacheKey, cancellationToken);
                if (!string.IsNullOrEmpty(cached))
                {
                    var roles = JsonSerializer.Deserialize<IReadOnlyCollection<Role>>(cached, RoleJsonOptions);
                    if (roles != null)
                        return roles;
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Не удалось прочитать роли из кэша для пользователя {UserId}.", userId);
            }
        }

        // Пока без Generated API — возвращаем пустой список. Когда подключите Generated, можно вызывать Keycloak API ролей.
        var rolesList = new List<Role>();
        if (_cache != null && rolesList.Count > 0)
        {
            try
            {
                await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(rolesList, RoleJsonOptions),
                    new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = CacheRolesTtl }, cancellationToken);
            }
            catch { /* ignore */ }
        }
        return rolesList;
    }
}
