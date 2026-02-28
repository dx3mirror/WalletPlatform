using System.Diagnostics;
using MediatR;

namespace WalletPlatform.Shared.Handlers.Behaviors.Diagnostic;

/// <summary>
/// Создаёт один span (Activity) на каждый запрос — имя = тип запроса. Подхватывается OpenTelemetry при добавлении источника <see cref="ActivitySourceName"/>.
/// </summary>
public class DefaultDiagnosticHandler<TRequest, TResponse> : IDiagnosticHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <summary>
    /// Имя ActivitySource для CQRS-спанов. Добавьте в OpenTelemetry: tracing.AddSource(DefaultDiagnosticHandler.ActivitySourceName).
    /// </summary>
    public const string ActivitySourceName = "WalletPlatform.Cqrs";

    private static readonly ActivitySource Source = new(ActivitySourceName);

    /// <inheritdoc />
    public Activity? PreHandle(TRequest request)
    {
        return Source.StartActivity(typeof(TRequest).Name, ActivityKind.Internal);
    }

    /// <inheritdoc />
    public void PostHandle(Activity? activity, TRequest request, TResponse response)
    {
        activity?.SetStatus(ActivityStatusCode.Ok);
    }
}
