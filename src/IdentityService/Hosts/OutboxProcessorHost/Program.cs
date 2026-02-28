using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WalletPlatform.IdentityService.Hosts.OutboxProcessorHost;
using WalletPlatform.IdentityService.Infrastructures.DataAccess.Common.Configurators;
using WalletPlatform.IdentityService.Infrastructures.DataAccess.Contexts;
using WalletPlatform.Shared.Contracts.Options;
using WalletPlatform.Shared.Hosts.Scheduling.Quartz;
using WalletPlatform.Shared.Runtime.Consumers;
using WalletPlatform.Shared.Infrastructures.Postgres.Extensions;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.Configure<StandOptions>(context.Configuration.GetSection(StandOptions.SectionName));
        services
            .AddPostgresDataAccess<IdentityServiceDbContext, IdentityServiceDbContextConfigurator>()
            .AddOutboxRepository()
            .AddProducerServices(context.Configuration)
            .AddSharedQuartz(
                context.Configuration,
                configure: null,
                modules: [new OutboxProcessorModule()]);
    })
    .Build();

await host.RunAsync();
