using Microsoft.AspNetCore.Http;
using WalletPlatform.Shared.Handlers.CorrelationId;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.CorrelationId;

/// <summary>
/// Читает Correlation ID из HttpContext.Items (устанавливается CorrelationIdMiddleware).
/// </summary>
internal sealed class HttpContextCorrelationIdAccessor : ICorrelationIdAccessor
{
    private const string CorrelationIdItemKey = "CorrelationId";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpContextCorrelationIdAccessor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <inheritdoc />
    public string? GetCorrelationId()
    {
        return _httpContextAccessor.HttpContext?.Items[CorrelationIdItemKey] as string;
    }
}
