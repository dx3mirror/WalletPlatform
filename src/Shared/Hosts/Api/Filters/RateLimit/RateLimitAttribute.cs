using WalletPlatform.Shared.Contracts.Contracts.Common;
using WalletPlatform.Shared.Contracts.Exceptions.Feature;
using WalletPlatform.Shared.Contracts.Utilities.Helpers;
using WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.ExceptionHandler;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WalletPlatform.Shared.Runtime.Api.Filters.RateLimit
{
    /// <summary>
    /// Атрибут над методами для ограничения количества попыток.
    /// </summary>
    public class RateLimitAttribute : ActionFilterAttribute
    {
        private readonly int _maxAttempts;
        private readonly int _delaySeconds;
        private readonly string? _uniqueParameter;
        private readonly JsonSerializerOptions _jsonSerializerOptions;

        /// <summary>
        /// Создаёт экземпляр <see cref="RateLimitAttribute"/>
        /// </summary>
        /// <param name="maxAttempts">Максимальное количество попыток.</param>
        /// <param name="delaySeconds">Период времени в секундах</param>
        public RateLimitAttribute(int maxAttempts, int delaySeconds)
        {
            _maxAttempts = maxAttempts;
            _delaySeconds = delaySeconds;

            _jsonSerializerOptions = new()
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All),
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };
            _jsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        }

        /// <summary>
        /// Создаёт экземпляр <see cref="RateLimitAttribute"/>
        /// </summary>
        /// <param name="maxAttempts">Максимальное количество попыток.</param>
        /// <param name="delaySeconds">Период времени в секундах</param>
        /// <param name="uniqueParameter">Уникальный параметр</param>
        public RateLimitAttribute(int maxAttempts, int delaySeconds, string uniqueParameter) 
            : this(maxAttempts, delaySeconds)
        {
            _uniqueParameter = uniqueParameter;
        }

        /// <inheritdoc/>
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var cache = context.HttpContext.RequestServices.GetService<IDistributedCache>() 
                        ?? throw new FeatureConfigurationException("Для ограничения попыток вызова методов, необходимо зарегистрировать Redis.");

            var key = GenerateClientKey(context);
            var attemptData = await cache.GetStringAsync(key);

            int attempts = 0;
            if (!string.IsNullOrEmpty(attemptData))
            {
                attempts = JsonSerializer.Deserialize<int>(attemptData);
            }

            if (attempts >= _maxAttempts)
            {
                context.HttpContext.Response.Headers.Append("Retry-After", new string[] { _delaySeconds.ToString() });
                context.Result = new ContentResult
                {
                    ContentType = "application/json",
                    Content = JsonSerializer.Serialize(
                        new ApiError((int)HttpStatusCode.TooManyRequests, $"Слишком много попыток. Повторите позже (через {_delaySeconds} сек.)."),
                        _jsonSerializerOptions),
                    StatusCode = (int)HttpStatusCode.TooManyRequests
                };
                return;
            }

            attempts++;
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(_delaySeconds)
            };
            await cache.SetStringAsync(key, JsonSerializer.Serialize(attempts), options);

            await next();
        }

        private string GenerateClientKey(ActionExecutingContext context)
        {
            var request = context.HttpContext.Request;
            IPAddress? originalIp = ClientRequestHelper.GetOriginalIp(request);
            var clientIp = originalIp?.ToString() ?? "unknown_ip";
            var path = request.Path.ToString().ToLowerInvariant();

            if (string.IsNullOrEmpty(_uniqueParameter))
            {
                return $"{clientIp}:{path}";
            }

            var value = (string?)context.ModelState[_uniqueParameter]?.RawValue;
            if (string.IsNullOrEmpty(value))
            {
                return $"{clientIp}:{path}";
            }

            return $"{clientIp}:{path}:{value}";
        }
    }
}
