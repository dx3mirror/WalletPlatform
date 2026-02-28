using WalletPlatform.Shared.Contracts.Options;
using Microsoft.AspNetCore.Authorization;

namespace WalletPlatform.Shared.Runtime.Attributes.TrustedNetwork
{
    /// <summary>
    /// Атрибут авторизации через доверенные сети.
    /// </summary>
    public sealed class TrustedNetworkAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// Конструктор.
        /// </summary>
        public TrustedNetworkAttribute()
        {
            AuthenticationSchemes = $"{TrustedNetworkOptions.Scheme}";
        }
    }
}
