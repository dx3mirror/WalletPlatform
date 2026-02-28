using System.Collections.Generic;

namespace WalletPlatform.Shared.Runtime.Features.AppFeatures.Base
{
    /// <summary>
    /// Настройки функциональностей.
    /// </summary>
    public class AppFeaturesOptions
    {
        /// <summary>
        /// Функциональности.
        /// </summary>
        public Dictionary<string, AppFeatureOptions> Features { get; set; } = [];
    }
}
