using WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization.Instances.SecurityService.Models;
using Microsoft.AspNetCore.Http;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization.Instances.SecurityService
{
    /// <summary>
    /// Валидатор токена через Security сервис.
    /// </summary>
    public interface ISecurityServiceTokenValidator
    {
        /// <summary>
        /// Проверяет запрос на то, что он пришел из доверенной сети.
        /// </summary>
        /// <param name="request">Запрос.</param>
        /// <param name="cancellationToken">Токен отмены.</param>
        /// <returns>Результат валидации.</returns>
        Task<SecurityServiceTokenValidationResult> ValidateAsync(HttpRequest request, CancellationToken cancellationToken);
    }
}
