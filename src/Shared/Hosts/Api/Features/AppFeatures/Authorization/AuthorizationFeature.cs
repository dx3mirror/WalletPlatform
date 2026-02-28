using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WalletPlatform.Shared.Contracts.Clients.Keycloak;
using WalletPlatform.Shared.Contracts.Clients.Options;
using WalletPlatform.Shared.Contracts.Exceptions.Feature;
using WalletPlatform.Shared.Contracts.Options;
using WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization.Instances.ExternalClient;
using WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization.Instances.Keycloak;
using WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization.Instances.SecurityService;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Authorization.Instances.TrustedNetwork;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Base;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization
{
    /// <summary>
    /// Функциональность авторизации.
    /// </summary>
    internal class AuthorizationFeature : AppFeature
    {
        /// <inheritdoc />
        public override void AddFeature(IServiceCollection services, IHostBuilder hostBuilder,
            ILoggingBuilder loggingBuilder)
        {
            base.AddFeature(services, hostBuilder, loggingBuilder);

            RegisterAuthorizationServices(services, OptionSection, Configuration);

            services.AddAuthorizationBuilder()
                .SetDefaultPolicy(new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build());
        }

        private static void RegisterAuthorizationServices(IServiceCollection services,
            IConfigurationSection? optionSection,
            IConfiguration? configuration)
        {
            if (optionSection == null)
            {
                return;
            }

            var options = optionSection.Get<AuthorizationFeatureOptions>()
                          ?? throw new FeatureConfigurationException(
                              "В конфигурации не удалось найти настройки авторизации.");
            var sections = options.Sections?.Count > 0
                ? options.Sections
                : optionSection.GetSection("Sections").GetChildren().ToList();
            var keycloakRegistered = false;
            foreach (var section in sections)
            {
                RegisterAuthorizationService(services, section, configuration, ref keycloakRegistered);
            }
        }

        private static void RegisterAuthorizationService(IServiceCollection services,
            IConfigurationSection optionSection,
            IConfiguration? configuration,
            ref bool keycloakRegistered)
        {
            var trustedNetworkOptions =
                optionSection.GetSection(TrustedNetworkOptions.Scheme).Get<TrustedNetworkOptions>();
            if (trustedNetworkOptions?.TrustedNetworks != null && trustedNetworkOptions.TrustedNetworks.Length > 0)
            {
                services.AddTrustedNetworkAuthenticate(optionSection);
            }

            // Извлекаем настройки безопасности из конфигурации и, если указана конечная точка валидации токена, 
            // регистрируем службы аутентификации. Это позволяет настроить проверку токенов на основе параметров конфигурации.
            var securityAuthorizationOptions =
                optionSection.GetSection(SecurityServiceOptions.Scheme).Get<SecurityServiceOptions>();
            if (!string.IsNullOrEmpty(securityAuthorizationOptions?.ValidationEndpoint))
            {
                services.AddSecurityServiceAuthenticate(optionSection);
            }

            var keycloakAuthorizationOptions = optionSection.GetSection(KeycloakAuthorizationOptions.Scheme)
                .Get<KeycloakAuthorizationOptions>();
            if (!string.IsNullOrEmpty(keycloakAuthorizationOptions?.Authority) && configuration != null && !keycloakRegistered)
            {
                services.AddKeycloakAuthenticate(configuration);
                keycloakRegistered = true;
            }

            var externalClientServiceSection = optionSection.GetSection(ExternalClientServiceOptions.Scheme);
            var externalClientServices = externalClientServiceSection.Get<ExternalClientServiceOptions[]>();
            
            if (externalClientServices != null && externalClientServices.Any(x => !string.IsNullOrEmpty(x?.SecretKey)))
            {
                services.AddExternalClientServiceAuthenticate(optionSection);
            }
        }

        /// <inheritdoc />
        public override void UseFeature(IApplicationBuilder application, IWebHostEnvironment environment)
        {
            base.UseFeature(application, environment);

            application.UseAuthentication();
            application.UseAuthorization();
        }
    }
}