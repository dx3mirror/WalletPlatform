using System.Text.Json;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace WalletPlatform.Shared.Handlers.Behaviors.Logger;

/// <summary>
/// Pipeline: логирование запроса/ответа. Сериализация только при включённом уровне Information.
/// </summary>
public class LoggerBehavior<TRequest, TResult>(
    ILogger<LoggerBehavior<TRequest, TResult>> logger,
    IHttpContextAccessor httpContextAccessor)
    : IPipelineBehavior<TRequest, TResult>
    where TRequest : notnull, IRequest<TResult>
{
    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = false };

    public async Task<TResult> Handle(TRequest request, RequestHandlerDelegate<TResult> next, CancellationToken cancellationToken)
    {
        var path = httpContextAccessor.HttpContext?.Request.Path.Value;

        if (logger.IsEnabled(LogLevel.Information))
        {
            var requestJson = SerializeOrEmpty(logger, request);
            logger.LogInformation("Request {Path}: {Request}", path, requestJson);
        }

        var response = await next();

        if (logger.IsEnabled(LogLevel.Information))
        {
            var responseJson = SerializeOrEmpty(logger, response);
            logger.LogInformation("Response {Path}: {Response}", path, responseJson);
        }

        return response;
    }

    private static string SerializeOrEmpty(ILogger logger, object? value)
    {
        if (value is null)
        {
            return string.Empty;
        }

        try
        {
            return JsonSerializer.Serialize(value, SerializerOptions);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Serialization failed during request/response logging");
            return string.Empty;
        }
    }
}
