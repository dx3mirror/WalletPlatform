using WalletPlatform.Shared.Hosts.Scheduling.Quartz.Options;

namespace WalletPlatform.Shared.Hosts.Scheduling.Quartz
{
    public static class LowLatencyDefaults
    {
        // 1) Самый быстрый, но НЕ shared
        public static SharedQuartzOptions InMemoryPerNode(string schedulerName) => new()
        {
            SchedulerName = schedulerName,
            SchedulerId = "NON_CLUSTERED",
            UsePersistentStore = false,
            Clustered = false,
            MaxConcurrency = 50,
            IdleWaitTime = TimeSpan.FromSeconds(1),  // минимум 1000ms 
            MisfireThreshold = TimeSpan.FromSeconds(5),
            BatchTriggerAcquisitionMaxCount = 1,
            BatchTriggerAcquisitionFireAheadTimeWindow = TimeSpan.Zero
        };

        // 2) Shared/run-once (через БД и кластер)
        public static SharedQuartzOptions PersistentClustered(string schedulerName) => new()
        {
            SchedulerName = schedulerName,
            SchedulerId = "AUTO",
            UsePersistentStore = true,
            Clustered = true,
            MaxConcurrency = 50,
            IdleWaitTime = TimeSpan.FromSeconds(5),  // чтобы не "ддосить" БД polling'ом 
            MisfireThreshold = TimeSpan.FromSeconds(10),
            BatchTriggerAcquisitionMaxCount = 1,
            BatchTriggerAcquisitionFireAheadTimeWindow = TimeSpan.Zero,
            IgnoreDuplicates = true,
            OverwriteExistingData = true,
            ClusterCheckinInterval = TimeSpan.FromSeconds(10),
            ClusterCheckinMisfireThreshold = TimeSpan.FromSeconds(20)
        };
    }
}
