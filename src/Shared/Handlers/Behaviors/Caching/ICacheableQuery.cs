namespace WalletPlatform.Shared.Handlers.Behaviors.Caching;

/// <summary>
/// Маркер запроса, результат которого кешируется в Redis (cache-aside в CachingBehavior).
/// </summary>
public interface ICacheableQuery
{
    /// <summary>
    /// Ключ кеша (уникальный для данного запроса).
    /// </summary>
    string GetCacheKey();

    /// <summary>
    /// Время жизни записи в кеше; null — использовать значение по умолчанию (5 мин).
    /// </summary>
    TimeSpan? GetExpiration() => null;
}
