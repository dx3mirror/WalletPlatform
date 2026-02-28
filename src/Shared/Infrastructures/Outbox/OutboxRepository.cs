using Microsoft.EntityFrameworkCore;
using System.Threading;
using WalletPlatform.Shared.Infrastructures.Postgres.Repositories;

namespace WalletPlatform.Shared.Infrastructures.Outbox;

/// <summary>
/// EF Core реализация IOutboxRepository.
/// </summary>
public class OutboxRepository(IRepository<OutboxMessage> context) : IOutboxRepository
{
    private readonly IRepository<OutboxMessage> _context = context;

    /// <inheritdoc/>
    public async Task Add(OutboxMessage message, CancellationToken cancellationToken)
    {
        await _context.AddAsync(message, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task AddRange(IEnumerable<OutboxMessage> messages, CancellationToken cancellationToken)
    {
        await _context.AddRangeAsync([.. messages], cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<OutboxMessage>> GetUnprocessedAsync(
        int batchSize,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        return await _context
            .Where(x => x.ProcessedAtUtc == null &&
                        (x.NextRetryAtUtc == null || x.NextRetryAtUtc <= now))
            .OrderBy(x => x.CreatedAtUtc)
            .Take(batchSize)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task MarkAsProcessedAsync(
        Guid messageId,
        CancellationToken cancellationToken)
    {
        await _context
            .Where(x => x.Id == messageId)
            .ExecuteUpdateAsync(
                s => s.SetProperty(x => x.ProcessedAtUtc, DateTimeOffset.UtcNow),
                cancellationToken);
    }

    /// <inheritdoc/>
    public async Task MarkAsFailedAsync(
        Guid messageId,
        string error,
        DateTimeOffset? nextRetryAt,
        CancellationToken cancellationToken)
    {
        await _context
            .Where(x => x.Id == messageId)
            .ExecuteUpdateAsync(
                s => s
                    .SetProperty(x => x.Error, error)
                    .SetProperty(x => x.RetryCount, x => x.RetryCount + 1)
                    .SetProperty(x => x.NextRetryAtUtc, nextRetryAt),
                cancellationToken);
    }
}

