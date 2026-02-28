using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace WalletPlatform.Shared.Infrastructures.Postgres.Session;

/// <summary>
/// EF Core сессия данных.
/// </summary>
/// <remarks>
/// Optimizations:
/// - sealed class для devirtualization
/// - ConfigureAwait(false) для async операций
/// - Proper async disposal
/// 
/// Note: Task вместо ValueTask — транзакционные операции всегда асинхронны.
/// </remarks>
public sealed class EntityFrameworkDataSession : IDataSession
{
    private readonly DbContext _context;
    private IDbContextTransaction? _transaction;
    private bool _disposed;

    public EntityFrameworkDataSession(DbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public bool HasActiveTransaction
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _transaction is not null;
    }

    /// <inheritdoc/>
    public async Task BeginTransactionAsync(CancellationToken cancellationToken)
    {
        ThrowIfDisposed();

        if (_transaction is not null)
            return; // Idempotent

        _transaction = await _context.Database
            .BeginTransactionAsync(cancellationToken)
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

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;

        // Rollback если транзакция не была закоммичена
        if (_transaction is not null)
        {
            try
            {
                await _transaction.RollbackAsync().ConfigureAwait(false);
            }
            catch
            {
                // Игнорируем ошибки при rollback в Dispose
            }

            await _transaction.DisposeAsync().ConfigureAwait(false);
            _transaction = null;
        }

        _disposed = true;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;

        // Sync dispose — rollback и cleanup
        try
        {
            _transaction?.Rollback();
        }
        catch
        {
            // Игнорируем ошибки при rollback в Dispose
        }

        _transaction?.Dispose();
        _transaction = null;
        _disposed = true;
    }
}
