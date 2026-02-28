using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using Newtonsoft.Json.Linq;
using System.IdentityModel.Tokens.Jwt;
using WalletPlatform.Clients.Keycloak;
using WalletPlatform.Clients.Keycloak.ExternalClients.Interfaces;
using WalletPlatform.Shared.Contracts.Authorization;
using WalletPlatform.Shared.Contracts.Clients.Keycloak;
using WalletPlatform.Shared.Contracts.Exceptions.Authorization;
using WalletPlatform.Shared.Contracts.Utilities.Helpers;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization.Instances.Keycloak
{
    /// <summary>
    /// Расширение для авторизации через Keycloak.
    /// </summary>
    internal static class KeycloakAuthorizationFeatureExtension
    {
        /// <summary>
        /// Регистрирует компоненты для аутентификации через Keycloak.
        /// </summary>
        /// <param name="services">Коллекция сервисов.</param>
        /// <param name="configuration">Конфигурация.</param>
        /// <returns>Коллекция сервисов.</returns>
        public static IServiceCollection AddKeycloakAuthenticate(this IServiceCollection services, IConfiguration configuration)
        {
            var optionsSection = configuration
                .GetSection(KeycloakAuthorizationOptions.AuthorizationSectionsConfigPath)
                .GetChildren()
                .FirstOrDefault(c => c.GetSection(KeycloakAuthorizationOptions.Scheme).Exists());
            var keycloakAuthorizationOptions = optionsSection?.GetSection(KeycloakAuthorizationOptions.Scheme).Get<KeycloakAuthorizationOptions>();

            services.AddKeycloakExternalApiClient(configuration);
            services.AddHttpClient();

            // Строка нужна, чтобы поле sub в claims не очищалось
            JsonWebTokenHandler.DefaultInboundClaimTypeMap.Clear(); 
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                    .AddJwtBearer(options =>
                    {
                        GetJwtBearerSettings(options, keycloakAuthorizationOptions);
                    });

            services.AddHttpContextAccessor();
            services.AddScoped<IAuthorizationData>(provider =>
            {
                var httpContextAccessor = provider.GetRequiredService<IHttpContextAccessor>();
                var context = httpContextAccessor.HttpContext ?? throw new AuthorizationException("Контекст доступа пуст.");

                var sub = context.User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);

                if (!Guid.TryParse(sub?.Value, out var userId))
                {
                    return new AuthorizationData();
                }

                var sid = context.User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sid);
                if (!Guid.TryParse(sid?.Value, out var session))
                {
                    return new AuthorizationData();
                }

                var request = context.Request;
                var userIp = ClientRequestHelper.GetOriginalIp(request);
                var userAgent = ClientRequestHelper.GetUserAgentHeader(request);
                var roles = ClientRequestHelper.GetRoles(context.User);
                return new AuthorizationData(userId, session, userIp?.ToString(), userAgent)
                {
                    Roles = roles
                };
            });
            services.AddTransient<IClaimsTransformation, ClaimsTransformer>();

            return services;
        }

        /// <summary>
        /// Возвращает настройки для авторизации по токену.
        /// </summary>
        /// <param name="options">Настройки токена.</param>
        /// <param name="keycloakAuthorizationOptions">настройки keycloak</param>
        internal static void GetJwtBearerSettings(JwtBearerOptions options, KeycloakAuthorizationOptions? keycloakAuthorizationOptions)
        {
            if (keycloakAuthorizationOptions == null)
            {
                return;
            }

            ConfigureBasicSettings(options, keycloakAuthorizationOptions);
            ConfigureTokenValidationParameters(options, keycloakAuthorizationOptions);
            ConfigureJwtBearerEvents(options);
        }

        /// <summary>
        /// Настраивает базовые параметры JWT Bearer.
        /// </summary>
        /// <param name="options">Настройки токена.</param>
        /// <param name="keycloakAuthorizationOptions">Настройки Keycloak.</param>
        private static void ConfigureBasicSettings(JwtBearerOptions options, KeycloakAuthorizationOptions keycloakAuthorizationOptions)
        {
            options.Authority = keycloakAuthorizationOptions.Authority;
            options.Audience = keycloakAuthorizationOptions.ClientId;
            options.RequireHttpsMetadata = keycloakAuthorizationOptions.RequireHttpsMetadata;
            options.MetadataAddress = keycloakAuthorizationOptions.MetadataAddress ?? string.Empty;
        }

        /// <summary>
        /// Настраивает параметры валидации токена.
        /// </summary>
        /// <param name="options">Настройки токена.</param>
        /// <param name="keycloakAuthorizationOptions">Настройки Keycloak.</param>
        private static void ConfigureTokenValidationParameters(JwtBearerOptions options, KeycloakAuthorizationOptions keycloakAuthorizationOptions)
        {
            var validAudiences = new List<string>();
            if (!string.IsNullOrEmpty(keycloakAuthorizationOptions.ClientId))
            {
                validAudiences.Add(keycloakAuthorizationOptions.ClientId);
            }
            if (!string.IsNullOrEmpty(keycloakAuthorizationOptions.Audience) && !validAudiences.Contains(keycloakAuthorizationOptions.Audience))
            {
                validAudiences.Add(keycloakAuthorizationOptions.Audience);
            }

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = validAudiences.Count > 0,
                ValidAudiences = validAudiences.Count > 0 ? validAudiences : null,
                ValidateLifetime = true,
                LifetimeValidator = LifetimeValidator,
            };
        }

        /// <summary>
        /// Настраивает события JWT Bearer.
        /// </summary>
        /// <param name="options">Настройки токена.</param>
        private static void ConfigureJwtBearerEvents(JwtBearerOptions options)
        {
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = OnMessageReceived,
                OnChallenge = HandleOnChallenge,
                OnTokenValidated = HandleOnTokenValidated
            };
        }

        /// <summary>
        /// Если заголовок Authorization пуст — подставляем токен из cookie (access_token) для запросов с credentials.
        /// </summary>
        private static Task OnMessageReceived(MessageReceivedContext context)
        {
            if (!string.IsNullOrEmpty(context.Token))
                return Task.CompletedTask;
            context.Request.Cookies.TryGetValue(CookieHelper.AccessTokenCookieName, out var cookieToken);
            if (!string.IsNullOrEmpty(cookieToken))
                context.Token = cookieToken;
            return Task.CompletedTask;
        }

        /// <summary>
        /// Обработчик события OnChallenge.
        /// </summary>
        /// <param name="context">Контекст вызова.</param>
        private static Task HandleOnChallenge(JwtBearerChallengeContext context)
        {
            context.HandleResponse();

            var payload = new JObject
            {
                ["error"] = context.Error,
                ["error_description"] = context.ErrorDescription,
                ["error_uri"] = context.ErrorUri
            };

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            return context.Response.WriteAsync(payload.ToString());
        }

        /// <summary>
        /// Обработчик события OnTokenValidated для проверки токена через introspection.
        /// </summary>
        /// <param name="context">Контекст валидации токена.</param>
        private static async Task HandleOnTokenValidated(TokenValidatedContext context)
        {
            var serviceProvider = context.HttpContext.RequestServices;
            var keycloakClient = serviceProvider.GetRequiredService<IKeycloakAuthorizationApiExternalClient>();

            var token = ExtractTokenFromContext(context);
            if (string.IsNullOrWhiteSpace(token))
            {
                context.Fail("Токен не найден.");
                return;
            }

            await ValidateTokenWithIntrospection(context, keycloakClient, token);
        }

        /// <summary>
        /// Извлекает токен из контекста валидации.
        /// </summary>
        /// <param name="context">Контекст валидации токена.</param>
        /// <returns>Токен или null, если токен не найден.</returns>
        private static string? ExtractTokenFromContext(TokenValidatedContext context)
        {
            // Для SignalR соединений токен передается в query string access_token
            // (см. ConfigureJwtBearerForSignalr в ServiceCollectionExtensions)
            // В OnMessageReceived токен устанавливается в context.Token, но в TokenValidatedContext
            // токен уже обработан и доступен через SecurityToken.RawData
            // Однако для надежности проверяем query string напрямую
            var accessTokenFromQuery = context.HttpContext.Request.Query["access_token"].ToString();
            if (!string.IsNullOrWhiteSpace(accessTokenFromQuery))
            {
                return accessTokenFromQuery;
            }

            // Пытаемся получить токен из SecurityToken (уже обработанный токен)
            if (context.SecurityToken is JwtSecurityToken jwtToken)
            {
                return jwtToken.RawData;
            }

            // Пытаемся получить токен из заголовка Authorization
            if (context.HttpContext.Request.Headers.TryGetValue(HeaderNames.Authorization, out var authHeader))
            {
                var authHeaderValue = authHeader.ToString();
                if (!string.IsNullOrEmpty(authHeaderValue) && 
                    authHeaderValue.StartsWith($"{JwtBearerDefaults.AuthenticationScheme} ", StringComparison.OrdinalIgnoreCase))
                {
                    return authHeaderValue.Substring(JwtBearerDefaults.AuthenticationScheme.Length + 1).Trim();
                }
            }

            return null;
        }

        /// <summary>
        /// Валидирует токен через Keycloak introspection.
        /// </summary>
        /// <param name="context">Контекст валидации токена.</param>
        /// <param name="keycloakClient">Клиент Keycloak.</param>
        /// <param name="token">Токен для валидации.</param>
        private static async Task ValidateTokenWithIntrospection(
            TokenValidatedContext context,
            IKeycloakAuthorizationApiExternalClient keycloakClient,
            string token)
        {
            try
            {
                var validationResponse = await keycloakClient.ValidateTokenAsync(token, context.HttpContext.RequestAborted);
                if (!validationResponse.IsActive)
                {
                    context.Fail("Токен неактивен или был отозван.");
                    return;
                }
            }
            catch (Exception ex)
            {
                // При ошибке проверки отклоняем запрос для безопасности
                context.Fail($"Ошибка при проверке токена: {ex.Message}");
            }
        }

        private static bool LifetimeValidator(DateTime? notBefore, DateTime? expires, SecurityToken securityToken, TokenValidationParameters validationParameters)
        {
            if (expires.HasValue)
            {
                var time = expires.Value.Kind == DateTimeKind.Utc ? expires.Value : expires.Value.ToUniversalTime();
                bool result = time > DateTime.UtcNow;
                return result;
            }

            return false;
        }
    }
}
