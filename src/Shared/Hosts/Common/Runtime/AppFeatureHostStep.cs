using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Base;

namespace WalletPlatform.Shared.Runtime.Runtime;

internal sealed class AppFeatureHostStep : IHostStep
{
    private readonly IAppFeature _feature;

    public AppFeatureHostStep(IAppFeature feature)
    {
        _feature = feature;
    }

    public int Order => _feature.Order;

    public void ConfigureServices(IServiceCollection services, IHostBuilder hostBuilder, ILoggingBuilder loggingBuilder)
        => _feature.AddFeature(services, hostBuilder, loggingBuilder);

    public void ConfigureServices(IServiceCollection services, IHostApplicationBuilder hostBuilder, ILoggingBuilder loggingBuilder)
        => _feature.AddFeature(services, hostBuilder, loggingBuilder);

    public void ConfigureApp(IApplicationBuilder application, IWebHostEnvironment environment)
        => _feature.UseFeature(application, environment);

    public void MapEndpoints(IEndpointRouteBuilder routeBuilder)
        => _feature.UseEndpoints(routeBuilder);
}
