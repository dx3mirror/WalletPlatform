namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Swagger
{
    /// <summary>
    /// Настройки Swagger'а
    /// </summary>
    internal class SwaggerFeatureOptions
    {
        /// <summary>
        /// Базовый путь (для OpenAPI Server.Url).
        /// </summary>
        public string BasePath { get; set; } = "";

        /// <summary>
        /// Отключить Swagger UI и раздачу swagger.json.
        /// </summary>
        public bool Disabled { get; set; }
    }
}
