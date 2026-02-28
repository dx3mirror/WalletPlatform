using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace WalletPlatform.Shared.Handlers.Behaviors.Caching;

/// <summary>
/// Pipeline: для запросов, реализующих ICacheableQuery, при попадании возвращает результат из кеша; при промахе вызывает handler и сохраняет результат в кеш.
/// </summary>
public sealed class CachingBehavior<TRequest, TResponse>(
    IDistributedCache cache,
    ILogger<CachingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull, IRequest<TResponse>
{
    private static readonly TimeSpan DefaultExpiration = TimeSpan.FromMinutes(5);
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ICacheableQuery cacheable)
        {
            return await next();
        }

        string key = cacheable.GetCacheKey();

        byte[]? cached = await cache.GetAsync(key, cancellationToken);
        if (cached is { Length: > 0 })
        {
            try
            {
                var value = JsonSerializer.Deserialize<TResponse>(cached, JsonOptions);
                if (value is not null)
                {
                    return value;
                }
            }
            catch (JsonException ex)
            {
                if (logger.IsEnabled(LogLevel.Warning))
                {
                    logger.LogWarning(ex, "Не удалось десериализовать кеш по ключу {Key}.", key);
                }
            }
        }

        TResponse response = await next();

        if (response is not null)
        {
            try
            {
                byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(response, JsonOptions);
                var expiration = cacheable.GetExpiration() ?? DefaultExpiration;
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration
                };
                await cache.SetAsync(key, bytes, options, cancellationToken);
            }
            catch (Exception ex)
            {
                if (logger.IsEnabled(LogLevel.Warning))
                {
                    logger.LogWarning(ex, "Не удалось записать в кеш по ключу {Key}.", key);
                }
            }
        }

        return response;
    }
}
