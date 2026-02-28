using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace WalletPlatform.Shared.Hosts.Scheduling.Quartz.Abstracts
{
    public interface IQuartzModule
    {
        // регистрация зависимостей jobs
        void RegisterJobs(IServiceCollection services);

        // расписание jobs/triggers
        // Важно: при persistent store используйте СТАБИЛЬНЫЕ JobKey/TriggerKey 
        void ScheduleJobs(IServiceCollectionQuartzConfigurator quartz);
    }
}
