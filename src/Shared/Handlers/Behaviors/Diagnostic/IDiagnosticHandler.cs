using System.Diagnostics;
using MediatR;

namespace WalletPlatform.Shared.Handlers.Behaviors.Diagnostic;

/// <summary>
/// Диагностический обработчик для запроса с доступом к ответу (Activity, трассировка).
/// </summary>
public interface IDiagnosticHandler<in TRequest, in TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <summary>
    /// Вызывается до обработки запроса. Может создать и начать Activity.
    /// </summary>
    Activity? PreHandle(TRequest request);

    /// <summary>
    /// Вызывается после успешной обработки. Может завершить Activity, записать теги.
    /// </summary>
    void PostHandle(Activity? activity, TRequest request, TResponse response);
}

/// <summary>
/// Диагностический обработчик для запроса без доступа к ответу.
/// </summary>
public interface IDiagnosticHandler<in TRequest>
    where TRequest : IBaseRequest
{
    /// <summary>
    /// Вызывается до обработки запроса. Может создать и начать Activity.
    /// </summary>
    Activity? PreHandle(TRequest request);

    /// <summary>
    /// Вызывается после успешной обработки.
    /// </summary>
    void PostHandle(Activity? activity, TRequest request);
}
