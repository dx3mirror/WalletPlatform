using WalletPlatform.Shared.Contracts.Clients.Options;
using WalletPlatform.Shared.Contracts.Exceptions.Feature;
using WalletPlatform.Shared.Contracts.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization.Instances.ExternalClient
{
    /// <summary>
    /// Расширение для авторизации внешних сервисов
    /// </summary>
    internal static class ExternalClientServiceAuthorizationFeatureExtensions
    {
        public static IServiceCollection AddExternalClientServiceAuthenticate(this IServiceCollection services,
            IConfigurationSection optionSection)
        {
            var externalClientServiceSection = optionSection.GetSection(ExternalClientServiceOptions.Scheme);
            var clientServices = externalClientServiceSection.Get<ExternalClientServiceOptions[]>();

            if (clientServices == null || clientServices.Length == 0)
            {
                throw new FeatureConfigurationException("Необходимо указать хотя бы один ExternalClientService");
            }

            // Валидируем все клиенты
            foreach (var clientOptions in clientServices)
            {
                ValidateClientOptions(clientOptions);
            }

            // Создаем словарь для быстрого поиска ключа по audience (только клиенты с заданными Audience и SecretKey)
            var audienceToKeyMap = clientServices
                .Where(x => !string.IsNullOrEmpty(x.ClientAudience) && !string.IsNullOrEmpty(x.SecretKey))
                .ToDictionary(x => x.ClientAudience!, x => new SymmetricSecurityKey(Encoding.UTF8.GetBytes(x.SecretKey!)));

            var validAudiences = clientServices.Select(x => x.ClientAudience).ToArray();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = true,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true,
                    ValidAudiences = validAudiences,
                    IssuerSigningKeyResolver = (token, securityToken, kid, parameters) =>
                    {
                        // Парсим токен без проверки подписи для получения audience
                        var handler = new JwtSecurityTokenHandler();
                        if (handler.CanReadToken(token))
                        {
                            try
                            {
                                var jwtToken = handler.ReadJwtToken(token);
                                var audience = jwtToken.Audiences.FirstOrDefault() ?? jwtToken.Claims
                                    .FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Aud)?.Value;

                                if (!string.IsNullOrEmpty(audience) && audienceToKeyMap.TryGetValue(audience, out var key))
                                {
                                    return new[] { key };
                                }
                            }
                            catch
                            {
                                // Если не удалось распарсить токен, возвращаем пустой массив
                            }
                        }

                        return Array.Empty<SecurityKey>();
                    }
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = HandleOnMessageReceived
                };
            });

            return services;
        }

        private static void ValidateClientOptions(ExternalClientServiceOptions? clientOptions)
        {
            if (string.IsNullOrEmpty(clientOptions?.SecretKey))
            {
                var audience = clientOptions?.ClientAudience ?? "Unknown";
                throw new FeatureConfigurationException($"Необходимо указать SecretKey для клиента {audience}");
            }
        }

        private static Task HandleOnMessageReceived(MessageReceivedContext context)
        {
            if (context.Request.Headers.TryGetValue(HeaderNames.Authorization, out var headerValue))
            {
                var token = headerValue.ToString().Split(" ").Last();
                if (!string.IsNullOrEmpty(token))
                {
                    context.Token = token;
                    return Task.CompletedTask;
                }
            }

            context.NoResult();
            return Task.CompletedTask;
        }
    }
}
