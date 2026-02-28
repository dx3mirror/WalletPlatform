using MediatR;
using WalletPlatform.IdentityService.Contracts.Users;
using WalletPlatform.Shared.Handlers.Behaviors.Caching;
using WalletPlatform.Shared.Handlers.Queries;

namespace WalletPlatform.IdentityService.Application.Handlers.Queries.GetCurrentUserContactData;

/// <summary>
/// Запрос контактных данных текущего пользователя. Результат кешируется по UserId (CachingBehavior).
/// </summary>
public sealed record GetCurrentUserContactDataQuery(Guid? UserId) : IQuery<UserContactDataResponse?>, ICacheableQuery
{
    private const string CacheKeyPrefix = "user:contact-data:";
    private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Ключ кеша по userId (для инвалидации при обновлении профиля).
    /// </summary>
    public static string GetCacheKeyFor(Guid userId) => CacheKeyPrefix + userId.ToString("N");

    /// <inheritdoc />
    public string GetCacheKey() => UserId.HasValue ? GetCacheKeyFor(UserId.Value) : CacheKeyPrefix + "anon";

    /// <inheritdoc />
    public TimeSpan? GetExpiration() => CacheExpiration;
}
