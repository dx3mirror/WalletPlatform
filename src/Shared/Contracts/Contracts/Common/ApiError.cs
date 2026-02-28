namespace WalletPlatform.Shared.Contracts.Contracts.Common;

/// <summary>
/// Модель ошибки API для ответа клиенту.
/// </summary>
public class ApiError
{
    public int StatusCode { get; set; }
    public string TraceId { get; set; } = "";
    public string Message { get; set; } = "";
    public string? Description { get; set; }
    public string? Url { get; set; }
    public bool IsErrorPropagated { get; set; }
    public object? Data { get; set; }

    public ApiError() { }

    public ApiError(int statusCode, string traceId, string message)
    {
        StatusCode = statusCode;
        TraceId = traceId;
        Message = message;
    }

    /// <summary>Конструктор по коду и сообщению (TraceId пустой).</summary>
    public ApiError(int statusCode, string message) : this(statusCode, "", message) { }
}
