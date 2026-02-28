using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using WalletPlatform.Shared.Contracts.Exceptions.Feature;
using WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Swagger.Filters;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Base;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Swagger;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Swagger.Filters;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Swagger
{
    /// <summary>
    /// функциональность swagger.
    /// </summary>
    internal class SwaggerFeature : AppFeature
    {
        public static readonly string JwtTokenScheme = "Bearer";

        public override void AddFeature(IServiceCollection services, IHostBuilder hostBuilder, ILoggingBuilder loggingBuilder)
        {
            base.AddFeature(services, hostBuilder, loggingBuilder);
            AddSwagger(services);
        }

        /// <inheritdoc />
        public override void AddFeature(IServiceCollection services, IHostApplicationBuilder hostBuilder, ILoggingBuilder loggingBuilder)
        {
            base.AddFeature(services, hostBuilder, loggingBuilder);
            AddSwagger(services);
        }

        /// <inheritdoc />
        public override void UseFeature(IApplicationBuilder application, IWebHostEnvironment environment)
        {
            base.UseFeature(application, environment);

            var swaggerOptions = OptionSection?.Get<SwaggerFeatureOptions>()
                            ?? throw new FeatureConfigurationException("В конфигурации не удалось найти настройки Swagger.");

            if (swaggerOptions.Disabled)
            {
                return;
            }

            application.UseSwagger();
            application.UseSwaggerUI(options =>
            {
                if (application is IEndpointRouteBuilder builder)
                {
                    var descriptions = builder.DescribeApiVersions();
                    foreach (var groupName in descriptions.Select(d => d.GroupName))
                    {
                        var url = $"{swaggerOptions.BasePath}/swagger/{groupName}/swagger.json";
                        var name = groupName.ToUpperInvariant();
                        options.SwaggerEndpoint(url, name);
                    }
                }
            });
        }

        /// <summary>
        /// Регистрация swagger.
        /// </summary>
        /// <param name="services">Коллекция сервисов.</param>
        /// <returns>Коллекция сервисов.</returns>
        private void AddSwagger(IServiceCollection services)
        {
            services.AddSingleton<IConfigureOptions<SwaggerGenOptions>, SwaggerDocConfigurer>();
            services.AddSwaggerGen(options => Configure(services, options));
        }

        internal void Configure(IServiceCollection services, SwaggerGenOptions options)
        {
            var swaggerOptions = OptionSection?.Get<SwaggerFeatureOptions>()
                            ?? throw new FeatureConfigurationException("В конфигурации не удалось найти настройки Swagger.");

            options.OperationFilter<AddTrustedNetworkHeaderFilter>();
            options.OperationFilter<ApiVersionFilter>();
            options.SchemaFilter<AddSwaggerRequiredSchemaFilter>();
            options.DocumentFilter<SwaggerBasePathFilter>(swaggerOptions.BasePath ?? "");
            // EnumDescriptionSchemaFilter отключён: при несовпадении версий Swashbuckle/Microsoft.OpenApi
            // тип не загружается (Method 'Apply' does not have an implementation). Включить после приведения фильтра к актуальному ISchemaFilter.
            // options.SchemaFilter<EnumDescriptionSchemaFilter>();
            SwaggerConfigure.MapTypes(options);

            options.AddSecurityDefinition(JwtTokenScheme, new OpenApiSecurityScheme
            {
                Description = $"Авторизация через токен. {Environment.NewLine} Введите 'Bearer' [space] и затем токен. {Environment.NewLine} Пример: 'Bearer 12345abcdef'",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = JwtTokenScheme,
                BearerFormat = "Bearer 12345abcdef"
            });

            options.AddSecurityRequirement(
                new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = JwtTokenScheme
                            },
                            Scheme = "oauth2",
                            Name = JwtTokenScheme,
                            In = ParameterLocation.Header
                        },
                        new List<string>()
                    }
                });

            RegisterXmlComments(options);
        }

        private static void RegisterXmlComments(SwaggerGenOptions options)
        {
            var assembly = Assembly.GetExecutingAssembly();
            IncludeXmlComments(options, assembly);

            var entryAssembly = Assembly.GetEntryAssembly();
            if (entryAssembly != null)
            {
                IncludeXmlComments(options, entryAssembly);
            }
        }

        private static void IncludeXmlComments(SwaggerGenOptions options, Assembly assembly)
        {
            var xmlFile = $"{assembly.GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (Path.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }
        }
    }
}
