using WalletPlatform.Clients.Keycloak;
using WalletPlatform.IdentityService.Application.AppServices.Implementations;
using WalletPlatform.IdentityService.Application.AppServices.Interfaces;
using WalletPlatform.IdentityService.Application.Handlers;
using WalletPlatform.IdentityService.Host.Controllers;
using WalletPlatform.IdentityService.Infrastructures.DataAccess.Common.Configurators;
using WalletPlatform.IdentityService.Infrastructures.DataAccess.Contexts;
using WalletPlatform.Shared.Handlers.Extensions;
using WalletPlatform.Shared.Runtime.Extensions;
using WalletPlatform.Shared.Infrastructures.ClickHouse.Extensions;
using WalletPlatform.Shared.Infrastructures.Elk.Extensions;
using WalletPlatform.Shared.Infrastructures.Mongo.Extensions;
using WalletPlatform.Shared.Infrastructures.Postgres.Extensions;
using ApiHostRegistrar = WalletPlatform.Shared.Runtime.Api.Extensions.HostRegistrar;

namespace WalletPlatform.IdentityService.Host.Extensions;

/// <summary>
/// Регистратор хоста IdentityService (по образцу Registrar в примерочном МС).
/// </summary>
public static class IdentityServiceHostExtensions
{
    /// <summary>
    /// Регистрация сервисов хоста IdentityService.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="hostBuilder">Builder хоста.</param>
    /// <param name="loggingBuilder">Builder логгирования.</param>
    /// <param name="configuration">Конфигурация.</param>
    public static IServiceCollection RegistrarServices(
        this IServiceCollection services,
        IHostBuilder hostBuilder,
        ILoggingBuilder loggingBuilder,
        IConfiguration configuration)
    {
        ApiHostRegistrar.Register(services);

        var currentAssembly = typeof(AuthenticationController).Assembly;
        services
            .AddRuntimeSteps(hostBuilder, loggingBuilder, configuration,
            [
                currentAssembly,
                typeof(ApiHostRegistrar).Assembly,
                typeof(WalletPlatform.Shared.Runtime.Extensions.HostRegistrar).Assembly
            ])
            .AddKeycloakExternalApiClient(configuration)
            .AddHttpClient()
            .AddPostgresDataAccess<IdentityServiceDbContext, IdentityServiceDbContextConfigurator>()
            .AddClickHouseInfrastructure(configuration)
            .AddElkInfrastructure(configuration)
            .AddMongoInfrastructure(configuration)
            .AddOutboxRepository()
            .AddScoped<IIdentityAuthenticationService, IdentityAuthenticationService>()
            .AddScoped<IIdentityUserReadService, IdentityUserReadService>()
            .AddScoped<IIdentityUserUpdateService, IdentityUserUpdateService>()
            .AddHandlers();

        return services;
    }

    private static IServiceCollection AddHandlers(this IServiceCollection services)
    {
        var handlersAssembly = typeof(AssemblyMarker).Assembly;
        return services
            .AddValidators(handlersAssembly)
            .AddMediatR(handlersAssembly);
    }
}
