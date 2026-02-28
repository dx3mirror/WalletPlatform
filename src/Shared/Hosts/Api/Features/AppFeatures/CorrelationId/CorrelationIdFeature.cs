using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WalletPlatform.Shared.Handlers.CorrelationId;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Base;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.CorrelationId;

/// <summary>
/// Регистрирует middleware и ICorrelationIdAccessor для трассировки по Correlation ID.
/// Должен выполняться в начале pipeline (Order &lt; Cors/ExceptionHandler).
/// </summary>
internal sealed class CorrelationIdFeature : AppFeature
{
    /// <inheritdoc />
    public override void AddFeature(IServiceCollection services, IHostBuilder hostBuilder, ILoggingBuilder loggingBuilder)
    {
        base.AddFeature(services, hostBuilder, loggingBuilder);
        services.AddHttpContextAccessor();
        services.AddScoped<ICorrelationIdAccessor, HttpContextCorrelationIdAccessor>();
    }

    /// <inheritdoc />
    public override void UseFeature(IApplicationBuilder application, IWebHostEnvironment environment)
    {
        base.UseFeature(application, environment);
        application.UseMiddleware<CorrelationIdMiddleware>();
    }
}
