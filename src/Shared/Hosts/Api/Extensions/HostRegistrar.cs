using Asp.Versioning;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;

namespace WalletPlatform.Shared.Runtime.Api.Extensions
{
    /// <summary>
    /// Регистрация для API.
    /// </summary>
    public static class HostRegistrar
    {
        /// <summary>
        /// Регистрация общих сервисов.
        /// </summary>
        /// <param name="services">Сервисы</param>
        public static void Register(this IServiceCollection services)
        {
            services.AddControllers()
                    .AddJsonOptions(x =>
                    {
                        x.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                        x.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                    });

            // Ренгистрация версионности.
            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'V";
                options.SubstituteApiVersionInUrl = true;
            });
            services.AddEndpointsApiExplorer();
        }

        /// <summary>
        /// Маппинг точек доступа.
        /// </summary>
        /// <param name="app">Данные приложения.</param>
        public static void MapServices(this WebApplication app)
        {
            app.Map("/ping", MapPingMethod);
            app.MapControllers();
        }

        /// <summary>
        /// Маппинг точки доступа ping'а.
        /// </summary>
        /// <param name="app">Данные приложения.</param>
        public static void MapPingMethod(this IApplicationBuilder app)
        {
            app.Run(async context =>
            {
                context.Response.StatusCode = StatusCodes.Status200OK;
                await context.Response.WriteAsync("pong");
            });
        }
    }
}
