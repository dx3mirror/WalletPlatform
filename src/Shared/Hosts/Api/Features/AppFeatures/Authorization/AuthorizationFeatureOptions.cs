using Microsoft.Extensions.Configuration;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization
{
    /// <summary>
    /// Настройки  функциональности авторизации.
    /// </summary>
    internal class AuthorizationFeatureOptions
    {
        /// <summary>
        /// Секции с настройками.
        /// </summary>
        public IReadOnlyCollection<IConfigurationSection> Sections { get; set; } = [];
    }
}
