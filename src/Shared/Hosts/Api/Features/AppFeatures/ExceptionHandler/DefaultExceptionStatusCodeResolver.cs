using System.Net;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using WalletPlatform.Shared.Contracts.Exceptions;
using WalletPlatform.Shared.Contracts.Exceptions.Authorization;
using WalletPlatform.Shared.Contracts.Exceptions.Common;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.ExceptionHandler;

/// <inheritdoc />
public sealed class DefaultExceptionStatusCodeResolver : IExceptionStatusCodeResolver
{
    /// <inheritdoc />
    public HttpStatusCode Resolve(HttpContext context, Exception exception)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        if (path.Contains("token/refresh", StringComparison.OrdinalIgnoreCase))
            return HttpStatusCode.Unauthorized;

        if (TryGetInner<AccessDeniedException>(exception, out _) && path.Contains("refresh", StringComparison.OrdinalIgnoreCase))
            return HttpStatusCode.Unauthorized;

        return exception switch
        {
            UnauthorizedAccessException => HttpStatusCode.Forbidden,
            ValidationException => HttpStatusCode.BadRequest,
            OperationCanceledException => HttpStatusCode.RequestTimeout,
            NotFoundException => HttpStatusCode.NotFound,
            RedirectException => HttpStatusCode.Redirect,
            AccessDeniedException => HttpStatusCode.Forbidden,
            ConflictException => HttpStatusCode.Conflict,
            HttpStatusException e => e.HttpStatusCode,
            _ => HttpStatusCode.InternalServerError,
        };
    }

    private static bool TryGetInner<T>(Exception? source, out T? result) where T : Exception
    {
        result = null;
        while (source != null)
        {
            if (source is T t)
            {
                result = t;
                return true;
            }
            source = source.InnerException;
        }
        return false;
    }
}
