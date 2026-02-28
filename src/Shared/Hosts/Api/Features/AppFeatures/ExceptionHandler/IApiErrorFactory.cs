using Microsoft.AspNetCore.Http;
using WalletPlatform.Shared.Contracts.Contracts.Common;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.ExceptionHandler;

/// <summary>
/// Создаёт ApiError для ответа клиенту (SRP, подмена в тестах).
/// </summary>
public interface IApiErrorFactory
{
    /// <summary>
    /// Строит модель ошибки по контексту, исключению и коду.
    /// </summary>
    ApiError Create(HttpContext context, Exception exception, int httpStatusCode);
}
