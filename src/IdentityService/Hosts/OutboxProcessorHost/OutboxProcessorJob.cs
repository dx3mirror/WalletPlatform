using System.Collections.Concurrent;
using System.Threading.Tasks.Dataflow;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quartz;
using WalletPlatform.Shared.Contracts.Options;
using WalletPlatform.Shared.Runtime.Consumers.Services.MessageSender;
using WalletPlatform.Shared.Infrastructures.Outbox;

namespace WalletPlatform.IdentityService.Hosts.OutboxProcessorHost;

/// <summary>
/// Outbox → Kafka. Пачка по блокам, блоки параллельно. Разметка в БД — после.
/// </summary>
[DisallowConcurrentExecution]
public sealed class OutboxProcessorJob : IJob
{
    /// <summary>Сообщений в одном блоке (один ActionBlock на блок).</summary>
    private const int BlockSize = 100;

    /// <summary>Сколько блоков обрабатывать параллельно (узлов).</summary>
    private const int ParallelBlocks = 5;

    /// <summary>За один запуск джобы читаем из БД до BlockSize * ParallelBlocks сообщений.</summary>
    private static readonly int BatchSize = BlockSize * ParallelBlocks;

    /// <summary>Параллельных отправок в Kafka внутри одного блока.</summary>
    private const int SendDegreeOfParallelism = 4;

    private const int PipelineBoundedCapacity = 50;

    /// <summary>Максимальное время одного запуска джобы; по истечении — отмена, необработанные сообщения подхватит следующий запуск.</summary>
    private static readonly TimeSpan RunTimeout = TimeSpan.FromMinutes(5);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxProcessorJob> _logger;
    private readonly StandOptions _standOptions;

    public OutboxProcessorJob(
        IServiceScopeFactory scopeFactory,
        ILogger<OutboxProcessorJob> logger,
        IOptions<StandOptions> standOptions)
    {
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _standOptions = standOptions?.Value ?? throw new ArgumentNullException(nameof(standOptions));
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var ct = context.CancellationToken;
        // Либо отмена Quartz (shutdown), либо таймаут одного запуска — прерываем выполнение.
        using var timeoutCts = new CancellationTokenSource(RunTimeout);
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(ct, timeoutCts.Token);
        var linkedCt = linkedCts.Token;

        using var scope = _scopeFactory.CreateScope();
        var outbox = scope.ServiceProvider.GetRequiredService<IOutboxRepository>();
        var messageSender = scope.ServiceProvider.GetRequiredService<IMessageSenderService>();

        var messages = await outbox.GetUnprocessedAsync(BatchSize, linkedCt);
        if (messages.Count == 0)
        {
            return;
        }

        _logger.LogInformation("OutboxProcessor: получено {Count} сообщений для отправки.", messages.Count);

        // Разбиваем пачку на блоки по BlockSize (например 5 блоков по 100). Каждый блок — свой ActionBlock.
        var chunks = messages.Chunk(BlockSize).ToList();
        var results = new ConcurrentBag<(Guid Id, string? Error, DateTimeOffset? NextRetryAt)>();

        // Параллельно обрабатываем до ParallelBlocks блоков (каждый блок — до SendDegreeOfParallelism отправок в Kafka).
        await Task.WhenAll(chunks.Select(chunk => ProcessBlockAsync(chunk, messageSender, results, linkedCt)));

        // Последовательная разметка в БД (один scope, один DbContext — без параллелизма).
        foreach (var (id, error, nextRetryAt) in results)
        {
            if (error is null)
            {
                await outbox.MarkAsProcessedAsync(id, linkedCt);
            }
            else
            {
                await outbox.MarkAsFailedAsync(id, error, nextRetryAt, linkedCt);
            }
        }
    }

    /// <summary>
    /// Один блок: ActionBlock, отправка в Kafka, результаты в results.
    /// </summary>
    private async Task ProcessBlockAsync(
        IReadOnlyList<OutboxMessage> chunk,
        IMessageSenderService messageSender,
        ConcurrentBag<(Guid Id, string? Error, DateTimeOffset? NextRetryAt)> results,
        CancellationToken ct)
    {
        var block = new ActionBlock<OutboxMessage>(
            async message =>
            {
                try
                {
                    var topic = $"{_standOptions.StandName}.{message.Type}";
                    await messageSender.SendToTopicAsync(topic, message.Payload, ct);
                    results.Add((message.Id, null, null));
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "OutboxProcessor: ошибка отправки сообщения {MessageId}.", message.Id);
                    results.Add((message.Id, ex.Message, DateTimeOffset.UtcNow.AddSeconds(30)));
                }
            },
            new ExecutionDataflowBlockOptions
            {
                MaxDegreeOfParallelism = SendDegreeOfParallelism,
                BoundedCapacity = PipelineBoundedCapacity,
                CancellationToken = ct
            });

        foreach (var message in chunk)
        {
            await block.SendAsync(message, ct);
        }

        block.Complete();
        await block.Completion;
    }
}
