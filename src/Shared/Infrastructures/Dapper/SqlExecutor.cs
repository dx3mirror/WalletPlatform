using System.Data;
using System.Runtime.CompilerServices;
using Dapper;
using Npgsql;

namespace WalletPlatform.Shared.Infrastructures.Dapper;

/// <summary>
/// PostgreSQL SQL executor. Lazy open, транзакции, async.
/// </summary>
public sealed class SqlExecutor : ISqlExecutor, IAsyncDisposable, IDisposable
{
    private readonly NpgsqlConnection _connection;
    private NpgsqlTransaction? _transaction;
    private bool _disposed;

    public SqlExecutor(IDapperConnectionFactory factory)
    {
        _connection = (NpgsqlConnection)factory.CreateConnection();
    }

    /// <inheritdoc/>
    public bool HasTransaction
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _transaction is not null;
    }

    #region Query

    /// <inheritdoc/>
    public async Task<IReadOnlyList<T>> QueryAsync<T>(
        string sql,
        CancellationToken cancellationToken,
        object? param = null)
    {
        await EnsureOpenAsync(cancellationToken).ConfigureAwait(false);
        
        var result = await _connection.QueryAsync<T>(
            new CommandDefinition(sql, param, _transaction, cancellationToken: cancellationToken))
            .ConfigureAwait(false);
        
        return result.AsList();
    }

    /// <inheritdoc/>
    public async Task<T?> QueryFirstOrDefaultAsync<T>(
        string sql,
        CancellationToken cancellationToken,
        object? param = null)
    {
        await EnsureOpenAsync(cancellationToken).ConfigureAwait(false);
        
        return await _connection.QueryFirstOrDefaultAsync<T>(
            new CommandDefinition(sql, param, _transaction, cancellationToken: cancellationToken))
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<T?> QuerySingleOrDefaultAsync<T>(
        string sql,
        CancellationToken cancellationToken,
        object? param = null)
    {
        await EnsureOpenAsync(cancellationToken).ConfigureAwait(false);
        
        return await _connection.QuerySingleOrDefaultAsync<T>(
            new CommandDefinition(sql, param, _transaction, cancellationToken: cancellationToken))
            .ConfigureAwait(false);
    }

    #endregion

    #region Execute

    /// <inheritdoc/>
    public async Task<int> ExecuteAsync(
        string sql,
        CancellationToken cancellationToken,
        object? param = null)
    {
        await EnsureOpenAsync(cancellationToken).ConfigureAwait(false);
        
        return await _connection.ExecuteAsync(
            new CommandDefinition(sql, param, _transaction, cancellationToken: cancellationToken))
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<T?> ExecuteScalarAsync<T>(
        string sql,
        CancellationToken cancellationToken,
        object? param = null)
    {
        await EnsureOpenAsync(cancellationToken).ConfigureAwait(false);
        
        return await _connection.ExecuteScalarAsync<T>(
            new CommandDefinition(sql, param, _transaction, cancellationToken: cancellationToken))
            .ConfigureAwait(false);
    }

    #endregion

    #region Multi-mapping

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TReturn>> QueryAsync<TFirst, TSecond, TReturn>(
        string sql,
        Func<TFirst, TSecond, TReturn> map,
        CancellationToken cancellationToken,
        object? param = null,
        string splitOn = "Id")
    {
        await EnsureOpenAsync(cancellationToken).ConfigureAwait(false);
        
        var result = await _connection.QueryAsync(
            new CommandDefinition(sql, param, _transaction, cancellationToken: cancellationToken),
            map,
            splitOn)
            .ConfigureAwait(false);
        
        return result.AsList();
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<TReturn>> QueryAsync<TFirst, TSecond, TThird, TReturn>(
        string sql,
        Func<TFirst, TSecond, TThird, TReturn> map,
        CancellationToken cancellationToken,
        object? param = null,
        string splitOn = "Id")
    {
        await EnsureOpenAsync(cancellationToken).ConfigureAwait(false);
        
        var result = await _connection.QueryAsync(
            new CommandDefinition(sql, param, _transaction, cancellationToken: cancellationToken),
            map,
            splitOn)
            .ConfigureAwait(false);
        
        return result.AsList();
    }

    #endregion

    #region Transaction

    /// <inheritdoc/>
    public async Task BeginTransactionAsync(
        CancellationToken cancellationToken,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
    {
        ThrowIfDisposed();

        if (_transaction is not null)
            return; // Idempotent

        await EnsureOpenAsync(cancellationToken).ConfigureAwait(false);
        _transaction = await _connection.BeginTransactionAsync(isolationLevel, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        ThrowIfDisposed();

        if (_transaction is null)
            return;

        await _transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        await DisposeTransactionAsync().ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task RollbackAsync(CancellationToken cancellationToken)
    {
        ThrowIfDisposed();

        if (_transaction is null)
            return;

        await _transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
        await DisposeTransactionAsync().ConfigureAwait(false);
    }

    #endregion

    #region Private

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private async Task EnsureOpenAsync(CancellationToken cancellationToken)
    {
        ThrowIfDisposed();
        
        if (_connection.State != ConnectionState.Open)
        {
            await _connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task DisposeTransactionAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.DisposeAsync().ConfigureAwait(false);
            _transaction = null;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }

    #endregion

    #region Dispose

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;

        if (_transaction is not null)
        {
            try { await _transaction.RollbackAsync().ConfigureAwait(false); }
            catch { /* ignore */ }
            await _transaction.DisposeAsync().ConfigureAwait(false);
            _transaction = null;
        }

        await _connection.DisposeAsync().ConfigureAwait(false);
        _disposed = true;
    }

    public void Dispose()
    {
        if (_disposed) return;

        try { _transaction?.Rollback(); }
        catch { /* ignore */ }
        _transaction?.Dispose();
        _transaction = null;
        _connection.Dispose();
        _disposed = true;
    }

    #endregion
}

