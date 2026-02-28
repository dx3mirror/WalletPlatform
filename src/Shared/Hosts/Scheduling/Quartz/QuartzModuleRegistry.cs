using WalletPlatform.Shared.Hosts.Scheduling.Quartz.Abstracts;

namespace WalletPlatform.Shared.Hosts.Scheduling.Quartz
{
    internal sealed class QuartzModuleRegistry : IQuartzModuleRegistry
    {
        private readonly List<IQuartzModule> _modules = new();
        public void Add(IQuartzModule module) => _modules.Add(module);
        public IReadOnlyList<IQuartzModule> Modules => _modules;
    }
}
