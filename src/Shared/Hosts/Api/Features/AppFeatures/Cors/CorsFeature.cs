using WalletPlatform.Shared.Contracts.Exceptions.Feature;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Base;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Cors
{
    /// <summary>
    /// Функциональность для работы CORS.
    /// </summary>
    internal class CorsFeature : AppFeature
    {
        private static readonly string CorsPolicyName = "WalletPlatformCorsPolicy";
        private static readonly char[] separator = [',', ';'];

        /// <inheritdoc />
        public override void AddFeature(IServiceCollection services, IHostBuilder hostBuilder, ILoggingBuilder loggingBuilder)
        {
            base.AddFeature(services, hostBuilder, loggingBuilder);

            var corsOptions = OptionSection?.Get<CorsFeatureOptions>()
                            ?? throw new FeatureConfigurationException("В конфигурации не удалось найти настройки CORS.");
            services.AddCors(options =>
            {
                var allowedOriginsRaw = corsOptions.AllowedOrigins ?? string.Empty;
                var allowedOrigins = allowedOriginsRaw
                    .Split(separator, StringSplitOptions.RemoveEmptyEntries)
                    .Select(o => o.Trim())
                    .Where(o => !string.IsNullOrWhiteSpace(o))
                    .ToArray();

                if (allowedOrigins.Length > 0)
                {
                    // Явно заданные origin — можно безопасно включить AllowCredentials
                    options.AddPolicy(CorsPolicyName, builder =>
                        builder
                            .WithOrigins(allowedOrigins)
                            .AllowAnyMethod()
                            .AllowAnyHeader()
                            .AllowCredentials());
                }
                else
                {
                    // Список не задан — разрешаем любые origin. AllowCredentials() нельзя: CORS не допускает wildcard + credentials.
                    options.AddPolicy(CorsPolicyName, builder =>
                        builder
                            .SetIsOriginAllowed(_ => true)
                            .AllowAnyMethod()
                            .AllowAnyHeader());
                }
            });
        }


        /// <inheritdoc />
        public override void UseFeature(IApplicationBuilder application, IWebHostEnvironment environment)
        {
            base.UseFeature(application, environment);

            application.UseCors(CorsPolicyName);
        }
    }
}
