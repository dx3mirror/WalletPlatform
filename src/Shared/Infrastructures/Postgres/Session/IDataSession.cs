namespace WalletPlatform.Shared.Infrastructures.Postgres.Session;

/// <summary>
/// Сессия для работы с данными (Unit of Work pattern).
/// </summary>
/// <remarks>
/// Note: Task вместо ValueTask, т.к. транзакционные операции всегда асинхронны.
/// </remarks>
public interface IDataSession : IAsyncDisposable, IDisposable
{
    /// <summary>
    /// Признак наличия активной транзакции.
    /// </summary>
    bool HasActiveTransaction { get; }

    /// <summary>
    /// Начинает транзакцию.
    /// </summary>
    Task BeginTransactionAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Подтверждает транзакцию.
    /// </summary>
    Task CommitAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Откатывает транзакцию.
    /// </summary>
    Task RollbackAsync(CancellationToken cancellationToken);
}
