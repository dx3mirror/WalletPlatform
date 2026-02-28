using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace WalletPlatform.Shared.Runtime.Runtime;

/// <summary>
/// Шаг конфигурации хоста.
/// </summary>
public interface IHostStep
{
    int Order { get; }

    void ConfigureServices(IServiceCollection services, IHostBuilder hostBuilder, ILoggingBuilder loggingBuilder);

    void ConfigureServices(IServiceCollection services, IHostApplicationBuilder hostBuilder, ILoggingBuilder loggingBuilder);

    void ConfigureApp(IApplicationBuilder application, IWebHostEnvironment environment);

    void MapEndpoints(IEndpointRouteBuilder routeBuilder);
}
