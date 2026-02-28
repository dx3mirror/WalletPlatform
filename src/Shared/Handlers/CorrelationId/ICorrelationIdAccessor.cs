namespace WalletPlatform.Shared.Handlers.CorrelationId;

/// <summary>
/// Доступ к Correlation ID текущего запроса/цепочки (для трассировки).
/// Устанавливается middleware из заголовка X-Correlation-Id или Activity.TraceId.
/// </summary>
public interface ICorrelationIdAccessor
{
    /// <summary>
    /// Возвращает Correlation ID текущего запроса или null, если не задан (например, фоновый job).
    /// </summary>
    string? GetCorrelationId();
}
