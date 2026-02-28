using WalletPlatform.Shared.Contracts.Clients.Options;
using WalletPlatform.Shared.Contracts.Authorization;
using WalletPlatform.Shared.Contracts.Exceptions.Authorization;
using WalletPlatform.Shared.Contracts.Utilities.Helpers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization.Instances.SecurityService
{
    /// <summary>
    /// Расширение для авторизации через SecurityService
    /// </summary>
    internal static class SecurityServiceAuthorizationFeatureExtensions
    {
        /// <summary>
        /// Регистрирует компоненты для аутентификации через SecurityService.
        /// </summary>
        /// <param name="services">Коллекция сервисов.</param>
        /// <param name="optionSection">Конфигурация секции SecurityService.</param>
        /// <returns>Коллекция сервисов.</returns>
        public static IServiceCollection AddSecurityServiceAuthenticate(this IServiceCollection services,
            IConfigurationSection optionSection)
        {
            var builder = services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme);
            builder.Services.AddScoped<ISecurityServiceTokenValidator, SecurityServiceTokenValidator>();
            services.AddTransient<IClaimsTransformation, ClaimsTransformer>();

            builder.AddScheme<SecurityServiceOptions, SecurityServiceTokenAuthorizationHandler>(
                        JwtBearerDefaults.AuthenticationScheme, o =>
                        {
                            optionSection.Bind(SecurityServiceOptions.Scheme, o);
                        });

            services.AddOptions<SecurityServiceOptions>()
                    .Configure(o =>
                    {
                        optionSection.Bind(SecurityServiceOptions.Scheme, o);
                    });

            services.AddHttpContextAccessor();
            services.AddScoped<IAuthorizationData>(provider =>
            {
                var httpContextAccessor = provider.GetRequiredService<IHttpContextAccessor>();
                var context = httpContextAccessor.HttpContext ??
                                throw new AuthorizationException("Контекст доступа пуст.");

                var sub = context.User.FindFirst(JwtRegisteredClaimNames.Sub);
                if (!Guid.TryParse(sub?.Value, out var userId))
                {
                    return new AuthorizationData();
                }

                var sid = context.User.FindFirst(JwtRegisteredClaimNames.Sid);
                if (!Guid.TryParse(sid?.Value, out var session))
                {
                    return new AuthorizationData();
                }

                var request = context.Request;
                var clientIpAddress = ClientRequestHelper.GetOriginalIp(request);
                var userAgentHeader = ClientRequestHelper.GetUserAgentHeader(request);
                var roles = ClientRequestHelper.GetRoles(context.User);
                return new AuthorizationData(userId, session, clientIpAddress?.ToString(), userAgentHeader)
                {
                    Roles = roles
                };
            });

            return services;
        }
    }
}
