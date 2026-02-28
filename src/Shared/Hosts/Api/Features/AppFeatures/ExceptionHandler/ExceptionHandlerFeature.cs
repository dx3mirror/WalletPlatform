using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Authorization.Instances.TrustedNetwork;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Base;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.ExceptionHandler;

/// <summary>
/// Функциональность обработки исключений (регистрирует резолвер, фабрику, middleware).
/// </summary>
internal sealed class ExceptionHandlerFeature : AppFeature
{
    /// <inheritdoc />
    public override void AddFeature(IServiceCollection services)
    {
        base.AddFeature(services);
        services.TryAddScoped<ITrustedNetworkValidator, NoOpTrustedNetworkValidator>();
        services.AddSingleton<IExceptionStatusCodeResolver, DefaultExceptionStatusCodeResolver>();
        services.AddScoped<IApiErrorFactory, DefaultApiErrorFactory>();
    }

    /// <inheritdoc />
    public override void UseFeature(IApplicationBuilder application, IWebHostEnvironment environment)
    {
        base.UseFeature(application, environment);
        application.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
