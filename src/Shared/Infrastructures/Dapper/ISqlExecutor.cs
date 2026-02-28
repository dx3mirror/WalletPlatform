using System.Data;

namespace WalletPlatform.Shared.Infrastructures.Dapper;

/// <summary>
/// Executor для SQL через Dapper.
/// </summary>
public interface ISqlExecutor
{
    #region Query

    /// <summary>
    /// Выполняет SELECT и возвращает список.
    /// </summary>
    Task<IReadOnlyList<T>> QueryAsync<T>(
        string sql,
        CancellationToken cancellationToken,
        object? param = null);

    /// <summary>
    /// Выполняет SELECT и возвращает первую запись или null.
    /// </summary>
    Task<T?> QueryFirstOrDefaultAsync<T>(
        string sql,
        CancellationToken cancellationToken,
        object? param = null);

    /// <summary>
    /// Выполняет SELECT и возвращает единственную запись или null.
    /// </summary>
    Task<T?> QuerySingleOrDefaultAsync<T>(
        string sql,
        CancellationToken cancellationToken,
        object? param = null);

    #endregion

    #region Execute

    /// <summary>
    /// Выполняет INSERT/UPDATE/DELETE и возвращает количество affected rows.
    /// </summary>
    Task<int> ExecuteAsync(
        string sql,
        CancellationToken cancellationToken,
        object? param = null);

    /// <summary>
    /// Выполняет запрос и возвращает скалярное значение.
    /// </summary>
    Task<T?> ExecuteScalarAsync<T>(
        string sql,
        CancellationToken cancellationToken,
        object? param = null);

    #endregion

    #region Multi-mapping (JOIN)

    /// <summary>
    /// Выполняет SELECT с JOIN и маппит на 2 типа.
    /// </summary>
    Task<IReadOnlyList<TReturn>> QueryAsync<TFirst, TSecond, TReturn>(
        string sql,
        Func<TFirst, TSecond, TReturn> map,
        CancellationToken cancellationToken,
        object? param = null,
        string splitOn = "Id");

    /// <summary>
    /// Выполняет SELECT с JOIN и маппит на 3 типа.
    /// </summary>
    Task<IReadOnlyList<TReturn>> QueryAsync<TFirst, TSecond, TThird, TReturn>(
        string sql,
        Func<TFirst, TSecond, TThird, TReturn> map,
        CancellationToken cancellationToken,
        object? param = null,
        string splitOn = "Id");

    #endregion

    #region Transaction

    /// <summary>
    /// Начинает транзакцию.
    /// </summary>
    Task BeginTransactionAsync(
        CancellationToken cancellationToken,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted);

    /// <summary>
    /// Коммитит транзакцию.
    /// </summary>
    Task CommitAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Откатывает транзакцию.
    /// </summary>
    Task RollbackAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Есть ли активная транзакция.
    /// </summary>
    bool HasTransaction { get; }

    #endregion
}

