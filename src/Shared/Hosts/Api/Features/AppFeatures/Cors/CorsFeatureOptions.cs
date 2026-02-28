namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Cors
{
    /// <summary>
    /// Настройки Cors'а
    /// </summary>
    internal class CorsFeatureOptions
    {
        /// <summary>
        /// Разрешенные хосты, через запятую
        /// </summary>
        public required string AllowedOrigins { get; set; }
    }
}
