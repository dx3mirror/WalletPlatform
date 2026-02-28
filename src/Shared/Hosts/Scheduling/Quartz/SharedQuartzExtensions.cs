using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Quartz;
using System.Globalization;
using WalletPlatform.Shared.Hosts.Scheduling.Quartz.Abstracts;
using WalletPlatform.Shared.Hosts.Scheduling.Quartz.Options;

namespace WalletPlatform.Shared.Hosts.Scheduling.Quartz
{
    public static class SharedQuartzExtensions
    {
        private const string SectionName = "SharedQuartz";

        public const string IdleWaitTime = "quartz.scheduler.idleWaitTime";
        public const string MisfireThreshold = "quartz.jobStore.misfireThreshold";
        public const string BatchMaxCount = "quartz.scheduler.batchTriggerAcquisitionMaxCount";
        public const string FireAheadWindow = "quartz.scheduler.batchTriggerAcquisitionFireAheadTimeWindow";
        public const string AcquireTriggersWithinLock = "quartz.jobStore.acquireTriggersWithinLock";

        public static IServiceCollection AddSharedQuartz(
            this IServiceCollection services,
            IConfiguration configuration,
            Action<SharedQuartzOptions>? configure = null,
            IQuartzModule[]? modules = null)
        {
            services.AddOptions<SharedQuartzOptions>()
                .Configure<IConfiguration>((o, cfg) => cfg.GetSection(SectionName).Bind(o))
                .PostConfigure(o => configure?.Invoke(o))
                .Validate(o => o.IdleWaitTime >= TimeSpan.FromMilliseconds(1000), "IdleWaitTime must be >= 1000ms (Quartz rule).")
                .ValidateOnStart();

            var moduleList = modules?.ToList() ?? [];
            foreach (var module in moduleList)
            {
                module.RegisterJobs(services);
            }

            services.AddSingleton<IQuartzModuleRegistry, QuartzModuleRegistry>();

            services.AddQuartz(q =>
            {
                var opts = configuration.GetSection("SharedQuartz").Get<SharedQuartzOptions>()
                           ?? new SharedQuartzOptions();

                configure?.Invoke(opts);

                if (!opts.Enabled)
                {
                    return;
                }

                q.SchedulerName = opts.SchedulerName;
                q.SchedulerId = opts.SchedulerId;

                q.SetProperty("quartz.scheduler.idleWaitTime", ((long)opts.IdleWaitTime.TotalMilliseconds).ToString());
                q.SetProperty("quartz.jobStore.misfireThreshold", ((long)opts.MisfireThreshold.TotalMilliseconds).ToString());
                q.SetProperty("quartz.scheduler.batchTriggerAcquisitionMaxCount", opts.BatchTriggerAcquisitionMaxCount.ToString());
                q.SetProperty("quartz.scheduler.batchTriggerAcquisitionFireAheadTimeWindow",
                    ((long)opts.BatchTriggerAcquisitionFireAheadTimeWindow.TotalMilliseconds).ToString());

                q.UseDefaultThreadPool(tp => tp.MaxConcurrency = opts.MaxConcurrency);

                if (!opts.UsePersistentStore)
                {
                    q.UseInMemoryStore();
                    return;
                }

                q.UsePersistentStore(s =>
                {
                    s.UseProperties = true;
                    s.PerformSchemaValidation = true;

                    var cs = configuration.GetConnectionString(opts.ConnectionStringName);
                    if (string.IsNullOrWhiteSpace(cs))
                    {
                        throw new InvalidOperationException(
                            $"Connection string not specified for Quartz DataSource. Set ConnectionStrings:{opts.ConnectionStringName} or run with environment that provides it (e.g. Development).");
                    }

                    s.UsePostgres(sql =>
                    {
                        sql.ConnectionString = cs;
                        sql.TablePrefix = opts.TablePrefix;
                    });

                    s.UseSystemTextJsonSerializer();

                    if (opts.Clustered)
                    {
                        s.UseClustering(c =>
                        {
                            c.CheckinInterval = opts.ClusterCheckinInterval;
                            c.CheckinMisfireThreshold = opts.ClusterCheckinMisfireThreshold;
                        });
                    }
                });

                if (opts.BatchTriggerAcquisitionMaxCount > 1)
                {
                    q.SetProperty("quartz.jobStore.acquireTriggersWithinLock", "true");
                }

                foreach (var module in moduleList)
                {
                    module.ScheduleJobs(q);
                }
            });

            // Если хочешь реально "выключать" Quartz — делай это ДО регистрации HostedService:
            // opts.Enabled лучше проверять единообразно — через опции из DI.
            services.AddSingleton<IValidateOptions<SharedQuartzOptions>, SharedQuartzEnabledGate>();

            services.AddQuartzHostedService(opt => opt.WaitForJobsToComplete = true);

            return services;
        }

        /// <summary>
        /// Гейт: если Enabled=false, то завалим валидацию и сервис не стартанёт.
        /// Альтернатива — условно не регистрировать Quartz вовсе (см. ниже).
        /// </summary>
        private sealed class SharedQuartzEnabledGate : IValidateOptions<SharedQuartzOptions>
        {
            public ValidateOptionsResult Validate(string? name, SharedQuartzOptions options)
            {
                if (options.Enabled)
                {
                    return ValidateOptionsResult.Success;
                }

                return ValidateOptionsResult.Fail("SharedQuartz is disabled.");
            }
        }

    }
}
