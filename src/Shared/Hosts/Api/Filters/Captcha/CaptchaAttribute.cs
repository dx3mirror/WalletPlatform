using WalletPlatform.Shared.Contracts.Clients.Captcha;
using WalletPlatform.Shared.Contracts.Contracts.Common;
using WalletPlatform.Shared.Contracts.Exceptions.Feature;
using WalletPlatform.Shared.Contracts.Utilities.Helpers;
using WalletPlatform.Shared.Runtime.Api.Enums;
using WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.ExceptionHandler;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WalletPlatform.Shared.Runtime.Api.Filters.Captcha
{
    /// <summary>
    /// Атрибут над методами для ограничения количества попыток с помощью капчи.
    /// </summary>
    public class CaptchaAttribute : ActionFilterAttribute
    {
        private readonly int _maxAttempts;
        private readonly int _delaySeconds;
        private readonly string? _sharedKey;
        private readonly JsonSerializerOptions _jsonSerializerOptions;

        /// <summary>
        /// Создаёт экземпляр <see cref="CaptchaAttribute"/>
        /// </summary>
        /// <param name="maxAttempts">Максимальное количество попыток.</param>
        /// <param name="delaySeconds">Период времени в секундах</param>
        /// <param name="sharedKey">Общий ключ для подсчета попыток.</param>
        public CaptchaAttribute(int maxAttempts, int delaySeconds, string? sharedKey = null)
        {
            _maxAttempts = maxAttempts;
            _delaySeconds = delaySeconds;
            _sharedKey = sharedKey;

            _jsonSerializerOptions = new()
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All),
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };
            _jsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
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
                if (context.HttpContext.Request.Headers.TryGetValue("Captcha-Token", out var token))
                {
                    var captchaService = context.HttpContext.RequestServices
                        .GetRequiredService<IRecaptchaV2ApiClient>();

                    var cancellationToken = new CancellationToken();
                    
                    await captchaService.VerifyAsync(token.ToString(), cancellationToken);

                    attempts = 0;
                }
                else
                {
                    context.Result = new ContentResult
                    {
                        ContentType = "application/json",
                        Content = JsonSerializer.Serialize(
                            new ApiError((int)ExtendedHttpStatusCode.RetryWith, "Для продолжения введите капчу."), 
                            _jsonSerializerOptions),
                        StatusCode = (int)ExtendedHttpStatusCode.RetryWith
                    };
                    
                    return;
                }
            }
            else
            {
                attempts++;
            }

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(_delaySeconds)
            };
            await cache.SetStringAsync(key, JsonSerializer.Serialize(attempts), options);

            context.HttpContext.Response.Headers["Captcha-Lost-Attempt"] = (_maxAttempts - attempts).ToString();
            
            await next();
        }

        private string GenerateClientKey(ActionExecutingContext context)
        {
            var request = context.HttpContext.Request;
            var originalIp = ClientRequestHelper.GetOriginalIp(request);
            var clientIp = originalIp?.ToString() ?? "unknown_ip";
            if(!string.IsNullOrEmpty(_sharedKey))
            { 
                return $"captcha_{clientIp}:{_sharedKey}";
            }

            var path = request.Path.ToString().ToLowerInvariant();
            return $"captcha_{clientIp}:{path}";
        }
    }
}