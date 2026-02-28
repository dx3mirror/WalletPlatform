using Microsoft.Extensions.DependencyInjection;
using Quartz;
using WalletPlatform.Shared.Hosts.Scheduling.Quartz.Abstracts;

namespace WalletPlatform.IdentityService.Hosts.OutboxProcessorHost;

/// <summary>
/// Модуль Quartz: регистрирует и планирует OutboxProcessorJob (чтение Outbox, отправка — TODO).
/// </summary>
public sealed class OutboxProcessorModule : IQuartzModule
{
    private const string JobKeyName = "OutboxProcessor";
    private const string TriggerKeyName = "OutboxProcessor-Trigger";

    /// <inheritdoc />
    public void RegisterJobs(IServiceCollection services)
    {
        services.AddScoped<OutboxProcessorJob>();
    }

    /// <inheritdoc />
    public void ScheduleJobs(IServiceCollectionQuartzConfigurator quartz)
    {
        var jobKey = new JobKey(JobKeyName);
        quartz.AddJob<OutboxProcessorJob>(opts => opts.WithIdentity(jobKey));

        quartz.AddTrigger(opts => opts
            .ForJob(jobKey)
            .WithIdentity(TriggerKeyName)
            .WithSimpleSchedule(x => x
                .WithIntervalInSeconds(10)
                .RepeatForever()));
    }
}
