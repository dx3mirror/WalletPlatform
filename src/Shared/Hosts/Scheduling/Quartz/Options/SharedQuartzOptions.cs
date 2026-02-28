namespace WalletPlatform.Shared.Hosts.Scheduling.Quartz.Options
{
    public sealed class SharedQuartzOptions
    {
        public bool Enabled { get; set; } = true;

        // Имя шедулера (одинаковое внутри одного "кластера")
        public string SchedulerName { get; set; } = "CompanyScheduler";

        // AUTO — правильнее для clustered (уникальный на ноду)
        public string SchedulerId { get; set; } = "AUTO";

        // Low-latency / throughput
        public int MaxConcurrency { get; set; } = 50;

        // Quartz rule: >= 1000ms; < 5000ms увеличивает DB querying (если JobStore на БД) 
        public TimeSpan IdleWaitTime { get; set; } = TimeSpan.FromSeconds(5);

        // Misfire threshold default 60s; для low-latency чаще 5–15s 
        public TimeSpan MisfireThreshold { get; set; } = TimeSpan.FromSeconds(10);

        // Batch acquisition
        public int BatchTriggerAcquisitionMaxCount { get; set; } = 1; // default 1 
        public TimeSpan BatchTriggerAcquisitionFireAheadTimeWindow { get; set; } = TimeSpan.Zero; // default 0 

        // Shared storage switch
        public bool UsePersistentStore { get; set; } = false;
        public bool Clustered { get; set; } = false;

        // Persistence
        public string ConnectionStringName { get; set; } = "Quartz";
        public string TablePrefix { get; set; } = "QRTZ_";

        // Cluster tuning
        public TimeSpan ClusterCheckinInterval { get; set; } = TimeSpan.FromSeconds(10);
        public TimeSpan ClusterCheckinMisfireThreshold { get; set; } = TimeSpan.FromSeconds(20);

        // Для persistent store: стабильные identity и защита от дублей — best practice 
        public bool IgnoreDuplicates { get; set; } = true;
        public bool OverwriteExistingData { get; set; } = true;
    }
}
