using System.Net;
using Microsoft.AspNetCore.Http;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.ExceptionHandler;

/// <summary>
/// Определяет HTTP-код ответа по контексту и исключению (SRP, тестируемость).
/// </summary>
public interface IExceptionStatusCodeResolver
{
    /// <summary>
    /// Возвращает HTTP-статус для ответа об ошибке.
    /// </summary>
    HttpStatusCode Resolve(HttpContext context, Exception exception);
}
