using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Swagger;

/// <summary>
/// Добавляет SwaggerDoc для каждой версии API при конфигурации опций (через DI, без BuildServiceProvider).
/// </summary>
internal sealed class SwaggerDocConfigurer : IConfigureOptions<SwaggerGenOptions>
{
    private readonly IApiVersionDescriptionProvider _provider;

    public SwaggerDocConfigurer(IApiVersionDescriptionProvider provider)
    {
        _provider = provider;
    }

    /// <inheritdoc />
    public void Configure(SwaggerGenOptions options)
    {
        foreach (var description in _provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, CreateInfoForApiVersion(description));
        }
    }

    private static OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description)
    {
        var assembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
        return new OpenApiInfo
        {
            Title = assembly.GetName().Name,
            Version = description.ApiVersion.ToString()
        };
    }
}
