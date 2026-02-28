using WalletPlatform.Shared.Runtime.Features.AppFeatures.Base;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Logging.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Settings.Configuration;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Logging
{
    /// <summary>
    /// Функциональность логирования.
    /// </summary>
    internal class LoggingFeature : AppFeature
    {
        /// <inheritdoc />
        public override void AddFeature(IServiceCollection services, IHostBuilder hostBuilder, ILoggingBuilder loggingBuilder)
        {
            base.AddFeature(services, hostBuilder, loggingBuilder);

            hostBuilder.UseSerilog(Configure);
        }

        internal static void Configure(HostBuilderContext host, LoggerConfiguration config)
        {
            config.MinimumLevel.Information();
            config.MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning);
            config.WriteTo.Console();
            var options = new ConfigurationReaderOptions { SectionName = "Features:Logging:Serilog" };
            config.ReadFrom.Configuration(host.Configuration, options);
            config.Enrich.WithEnvironment(host.Configuration, host.HostingEnvironment);
        }
    }
}
