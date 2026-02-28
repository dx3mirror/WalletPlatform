namespace WalletPlatform.Shared.Hosts.Scheduling.Quartz.Abstracts
{
    public interface IQuartzModuleRegistry
    {
        void Add(IQuartzModule module);
        IReadOnlyList<IQuartzModule> Modules { get; }
    }
}
