using System.Diagnostics;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using WalletPlatform.Shared.Contracts.Contracts.Common;
using WalletPlatform.Shared.Contracts.Exceptions.Authorization;
using WalletPlatform.Shared.Contracts.Exceptions;
using WalletPlatform.Shared.Contracts.Exceptions.Abstract;
using WalletPlatform.Shared.Contracts.Exceptions.Common;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Authorization.Instances.TrustedNetwork;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.ExceptionHandler;

/// <inheritdoc />
public sealed class DefaultApiErrorFactory(
    IHostEnvironment environment,
    ITrustedNetworkValidator? trustedNetworkValidator) : IApiErrorFactory
{
    /// <inheritdoc />
    public ApiError Create(HttpContext context, Exception exception, int httpStatusCode)
    {
        var traceId = GetTraceId(context);

        if (!environment.IsDevelopment() && trustedNetworkValidator != null)
        {
            var validationResult = trustedNetworkValidator.Validate(context.Request);
            if (!validationResult)
            {
                return new ApiError(httpStatusCode, traceId, $"Произошло исключение '{exception.GetType().FullName}': {exception.Message}")
                { Description = exception.ToString() };
            }
        }

        if (TryGetInner<UnauthorizedAccessException>(exception, out _))
            return new ApiError(httpStatusCode, traceId, "Отсутствуют права на выполнение действия");

        if (TryGetInner<OperationCanceledException>(exception, out _))
            return new ApiError(httpStatusCode, traceId, "Операция была отменена");

        if (TryGetInner<ValidationException>(exception, out var ve))
            return new ApiError(httpStatusCode, traceId, "Переданы невалидные данные") { Description = ve!.Message };

        if (TryGetInner<ReadableException>(exception, out var re))
            return new ApiError(httpStatusCode, traceId, re!.Message) { Description = re.Description, IsErrorPropagated = true };

        if (TryGetInner<ConflictException>(exception, out var ce))
            return new ApiError(httpStatusCode, traceId, ce!.Message) { Description = ce.Description, Url = ce.Url };

        if (TryGetInner<RedirectException>(exception, out var rue))
            return new ApiError(httpStatusCode, traceId, rue!.Message) { Description = rue.Message, Url = rue.RedirectUrl };

        if (TryGetInner<AccessDeniedException>(exception, out var ade))
            return new ApiError(httpStatusCode, traceId, ade!.Message);

        if (exception is HttpStatusException httpStatusException)
        {
            return new ApiError((int)httpStatusException.HttpStatusCode, traceId, httpStatusException.Message)
            { Description = httpStatusException.ToString() };
        }

        return new ApiError(httpStatusCode, traceId, "Произошла непредвиденная ошибка")
        {
            Description = "Произошла ошибка при выполнении запроса. Пожалуйста, попробуйте позже. " +
                          "Если ошибка повторяется, обратитесь к администратору системы или службе технической поддержки."
        };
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
