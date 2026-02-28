using System.Threading.Channels;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using WalletPlatform.Shared.Infrastructures.Mongo.Options;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Repositories;

/// <summary>
/// Группирует входящие операции записи и отправляет в MongoDB через bulk.
/// </summary>
internal sealed class MongoWriteCoordinator : BackgroundService, IMongoWriteCoordinator
{
    private readonly IMongoDirectRepository _directRepository;
    private readonly ILogger<MongoWriteCoordinator> _logger;
    private readonly MongoWriteCoordinatorOptions _options;
    private readonly Channel<WriteRequest> _channel;

    public MongoWriteCoordinator(
        IMongoDirectRepository directRepository,
        IOptions<MongoOptions> options,
        ILogger<MongoWriteCoordinator> logger)
    {
        _directRepository = directRepository;
        _logger = logger;
        _options = options.Value.WriteCoordinator;

        _channel = Channel.CreateBounded<WriteRequest>(new BoundedChannelOptions(_options.ChannelCapacity)
        {
            SingleReader = true,
            SingleWriter = false,
            FullMode = BoundedChannelFullMode.Wait,
            AllowSynchronousContinuations = false
        });
    }

    public async ValueTask EnqueueAsync(
        string collectionName,
        WriteModel<BsonDocument> operation,
        CancellationToken cancellationToken = default)
    {
        ValidateCollectionName(collectionName);
        ArgumentNullException.ThrowIfNull(operation);

        var request = new WriteRequest(collectionName, operation);

        await _channel.Writer.WriteAsync(request, cancellationToken).ConfigureAwait(false);
        await request.Completion.Task.ConfigureAwait(false);
    }

    public async ValueTask EnqueueBatchAsync(
        string collectionName,
        IReadOnlyCollection<WriteModel<BsonDocument>> operations,
        CancellationToken cancellationToken = default)
    {
        ValidateCollectionName(collectionName);
        ArgumentNullException.ThrowIfNull(operations);

        if (operations.Count == 0)
        {
            return;
        }

        var completionTasks = new List<Task>(operations.Count);
        foreach (var operation in operations)
        {
            ArgumentNullException.ThrowIfNull(operation);

            var request = new WriteRequest(collectionName, operation);
            await _channel.Writer.WriteAsync(request, cancellationToken).ConfigureAwait(false);
            completionTasks.Add(request.Completion.Task);
        }

        await Task.WhenAll(completionTasks).ConfigureAwait(false);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var buffer = new List<WriteRequest>(_options.BatchSize);
        var reader = _channel.Reader;

        try
        {
            while (await reader.WaitToReadAsync(stoppingToken).ConfigureAwait(false))
            {
                if (!reader.TryRead(out var first))
                {
                    continue;
                }

                buffer.Clear();
                buffer.Add(first);

                var flushUntil = DateTime.UtcNow.AddMilliseconds(_options.FlushIntervalMs);

                while (buffer.Count < _options.BatchSize)
                {
                    while (buffer.Count < _options.BatchSize && reader.TryRead(out var next))
                    {
                        buffer.Add(next);
                    }

                    if (buffer.Count >= _options.BatchSize)
                    {
                        break;
                    }

                    TimeSpan remaining = flushUntil - DateTime.UtcNow;
                    if (remaining <= TimeSpan.Zero)
                    {
                        break;
                    }

                    Task<bool> waitReadTask = reader.WaitToReadAsync(stoppingToken).AsTask();
                    Task delayTask = Task.Delay(remaining, stoppingToken);
                    Task completedTask = await Task.WhenAny(waitReadTask, delayTask).ConfigureAwait(false);

                    if (completedTask == delayTask)
                    {
                        break;
                    }
                }

                await FlushAsync(buffer, stoppingToken).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // Ignore cancellation path.
        }
        finally
        {
            while (reader.TryRead(out var pending))
            {
                pending.Completion.TrySetCanceled(stoppingToken);
            }
        }
    }

    private async Task FlushAsync(IReadOnlyList<WriteRequest> buffer, CancellationToken cancellationToken)
    {
        if (buffer.Count == 0)
        {
            return;
        }

        var groups = buffer
            .GroupBy(x => x.CollectionName, StringComparer.Ordinal)
            .ToArray();

        if (_options.MaxCollectionParallelism <= 1 || groups.Length == 1)
        {
            foreach (var group in groups)
            {
                await FlushCollectionGroupAsync(group, cancellationToken).ConfigureAwait(false);
            }

            return;
        }

        using var semaphore = new SemaphoreSlim(_options.MaxCollectionParallelism, _options.MaxCollectionParallelism);
        var tasks = groups.Select(async group =>
        {
            await semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                await FlushCollectionGroupAsync(group, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                semaphore.Release();
            }
        });

        await Task.WhenAll(tasks).ConfigureAwait(false);
    }

    private async Task FlushCollectionGroupAsync(
        IGrouping<string, WriteRequest> group,
        CancellationToken cancellationToken)
    {
        WriteRequest[] requests = group.ToArray();
        var operations = requests.Select(x => x.Operation).ToArray();

        try
        {
            await _directRepository.BulkWriteAsync(
                group.Key,
                operations,
                _options.IsOrdered,
                cancellationToken).ConfigureAwait(false);

            for (int i = 0; i < requests.Length; i++)
            {
                requests[i].Completion.TrySetResult(true);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Mongo bulk write failed for collection {Collection}.", group.Key);
            for (int i = 0; i < requests.Length; i++)
            {
                requests[i].Completion.TrySetException(ex);
            }
        }
    }

    private static void ValidateCollectionName(string collectionName)
    {
        if (string.IsNullOrWhiteSpace(collectionName))
        {
            throw new ArgumentException("Collection name must not be empty.", nameof(collectionName));
        }
    }

    private sealed class WriteRequest
    {
        public string CollectionName { get; }

        public WriteModel<BsonDocument> Operation { get; }

        public TaskCompletionSource<bool> Completion { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public WriteRequest(string collectionName, WriteModel<BsonDocument> operation)
        {
            CollectionName = collectionName;
            Operation = operation;
        }
    }
}
