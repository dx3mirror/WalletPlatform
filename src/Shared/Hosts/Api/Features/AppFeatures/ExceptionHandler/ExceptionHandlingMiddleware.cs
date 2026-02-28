using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using System.Diagnostics;
using WalletPlatform.Shared.Contracts.Contracts.Common;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.ExceptionHandler;

/// <summary>
/// Middleware для обработки необработанных исключений: логирование, маппинг в HTTP-код и ApiError (SOLID: делегирует резолверу и фабрике).
/// </summary>
public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    IExceptionStatusCodeResolver statusCodeResolver,
    ILogger<ExceptionHandlingMiddleware> logger,
    IHostEnvironment environment)
{
    private const string LogTemplate = "TraceId: {TraceId}. HTTP {Method} {Path} ответ {StatusCode}";

    private static readonly JsonSerializerOptions ErrorJsonOptionsIndented = CreateErrorOptions(writeIndented: true);
    private static readonly JsonSerializerOptions ErrorJsonOptionsCompact = CreateErrorOptions(writeIndented: false);

    private static JsonSerializerOptions CreateErrorOptions(bool writeIndented) => new()
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All),
        WriteIndented = writeIndented,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    static ExceptionHandlingMiddleware()
    {
        ErrorJsonOptionsIndented.Converters.Add(new JsonStringEnumConverter());
        ErrorJsonOptionsCompact.Converters.Add(new JsonStringEnumConverter());
    }

    private static readonly HashSet<string> HeaderWhitelist = new(StringComparer.OrdinalIgnoreCase)
    {
        "User-Agent", "Content-Length", "Content-Type", "Referer",
        "X-Forwarded-Host", "X-Forwarded-Server", "X-Real-IP", "X-Forwarded-For", "Host",
    };

    /// <summary>
    /// Обрабатывает запрос; при исключении логирует, строит ApiError и возвращает JSON.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            var statusCode = statusCodeResolver.Resolve(context, exception);
            LogError(context, exception, (int)statusCode);

            var apiErrorFactory = context.RequestServices.GetRequiredService<IApiErrorFactory>();
            ApiError apiError = apiErrorFactory.Create(context, exception, (int)statusCode);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;
            var jsonOptions = environment.IsDevelopment() ? ErrorJsonOptionsIndented : ErrorJsonOptionsCompact;
            await JsonSerializer.SerializeAsync(context.Response.Body, apiError, jsonOptions);
        }
    }

    private void LogError(HttpContext context, Exception exception, int statusCode)
    {
        var path = context.Features.Get<IHttpRequestFeature>()?.RawTarget ?? context.Request.Path.ToString();
        var traceId = GetTraceId(context);

        var headers = context.Request.Headers
            .Where(h => HeaderWhitelist.Contains(h.Key))
            .ToDictionary(v => v.Key, v => v.Value.ToString());

        using (LogContext.PushProperty("Request.TraceIdentifier", context.TraceIdentifier))
        using (LogContext.PushProperty("Request.UserIdentityName", context.User?.Identity?.Name ?? string.Empty))
        using (LogContext.PushProperty("Request.ConnectionIpAddress", context.Connection?.RemoteIpAddress?.ToString() ?? string.Empty))
        using (LogContext.PushProperty("Request.Headers", headers, destructureObjects: true))
        using (LogContext.PushProperty("Request.DisplayUrl", context.Request.GetDisplayUrl()))
        {
            logger.LogError(exception, LogTemplate, traceId, context.Request.Method, path, statusCode);
        }
    }

    private static string GetTraceId(HttpContext context)
    {
        var activity = Activity.Current;
        if (activity == null)
            return context.TraceIdentifier;

        return activity.IdFormat switch
        {
            ActivityIdFormat.Hierarchical => activity.RootId ?? string.Empty,
            ActivityIdFormat.W3C => activity.TraceId.ToHexString(),
            _ => string.Empty,
        };
    }
}
