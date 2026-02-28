using Microsoft.EntityFrameworkCore;
using WalletPlatform.Shared.Infrastructures.Postgres.Repositories;

namespace WalletPlatform.Shared.Infrastructures.Outbox;

/// <summary>
/// EF Core реализация IInboxRepository.
/// </summary>
public class InboxRepository(IRepository<InboxMessage> context) : IInboxRepository
{
    private readonly IRepository<InboxMessage> _context = context;

    /// <inheritdoc/>
    public async Task<bool> ExistsAsync(Guid messageId, CancellationToken cancellationToken)
    {
        return await _context
            .AsQueryable()
            .AnyAsync(x => x.Id == messageId, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task AddAsync(InboxMessage message, CancellationToken cancellationToken)
    {
        await _context.AddAsync(message, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task MarkAsProcessedAsync(
        Guid messageId,
        string consumerName,
        CancellationToken cancellationToken)
    {
        await _context
            .Where(x => x.Id == messageId)
            .ExecuteUpdateAsync(
                s => s
                    .SetProperty(x => x.ProcessedAtUtc, DateTimeOffset.UtcNow)
                    .SetProperty(x => x.ConsumerName, consumerName),
                cancellationToken);
    }

    /// <inheritdoc/>
    public async Task MarkAsFailedAsync(
        Guid messageId,
        string error,
        CancellationToken cancellationToken)
    {
        await _context
            .Where(x => x.Id == messageId)
            .ExecuteUpdateAsync(
                s => s.SetProperty(x => x.Error, error),
                cancellationToken);
    }
}

