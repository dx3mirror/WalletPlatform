using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.CorrelationId;

/// <summary>
/// Устанавливает Correlation ID в начале запроса: из заголовка X-Correlation-Id или Activity.TraceId.
/// </summary>
public sealed class CorrelationIdMiddleware
{
    private const string CorrelationIdItemKey = "CorrelationId";
    private const string CorrelationIdHeaderName = "X-Correlation-Id";

    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public Task InvokeAsync(HttpContext context)
    {
        string? correlationId = context.Request.Headers[CorrelationIdHeaderName].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(correlationId) && Activity.Current != null)
        {
            correlationId = Activity.Current.TraceId.ToHexString();
        }

        if (!string.IsNullOrWhiteSpace(correlationId))
        {
            context.Items[CorrelationIdItemKey] = correlationId;
        }

        return _next(context);
    }
}
