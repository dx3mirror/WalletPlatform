using System.Text.Json;
using System.Threading.Tasks.Dataflow;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WalletPlatform.Shared.Contracts.Abstract;
using WalletPlatform.Shared.Contracts.Options;
using WalletPlatform.Shared.Runtime.Consumers.Exceptions;
using WalletPlatform.Shared.Runtime.Consumers.Options;
using WalletPlatform.Shared.Runtime.Consumers.Services.Builders;

namespace WalletPlatform.Shared.Runtime.Consumers.Services.Consumers;

/// <summary>
/// Базовый Kafka consumer с Dataflow: backpressure (BoundedCapacity) и опциональный DOP.
/// </summary>
public abstract class BaseKafkaTopicConsumer<TEvent> : BaseKafkaTopicEventConsumer, IKafkaTopicConsumer<TEvent> where TEvent : IEvent
{
    public virtual string TopicName { get; } = typeof(TEvent).FullName!.ToLower();
    public virtual string ConsumerGroupName { get; }

    private readonly IKafkaConsumerBuilder _kafkaConsumerBuilder;
    private readonly IKafkaProducerBuilder _kafkaProducerBuilder;
    private readonly ILogger _logger;
    private readonly StandOptions _standOptions;
    private readonly KafkaOptions _kafkaOptions;

    protected BaseKafkaTopicConsumer(
        IKafkaConsumerBuilder kafkaConsumerBuilder,
        IKafkaProducerBuilder kafkaProducerBuilder,
        IOptions<StandOptions> standOptions,
        IOptions<KafkaOptions> kafkaOptions,
        ILogger logger)
    {
        _kafkaConsumerBuilder = kafkaConsumerBuilder ?? throw new ArgumentNullException(nameof(kafkaConsumerBuilder));
        _kafkaProducerBuilder = kafkaProducerBuilder ?? throw new ArgumentNullException(nameof(kafkaProducerBuilder));
        _standOptions = standOptions?.Value ?? throw new ArgumentNullException(nameof(standOptions));
        _kafkaOptions = kafkaOptions?.Value ?? throw new ArgumentNullException(nameof(kafkaOptions));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        ConsumerGroupName = $"{GetType().Namespace}.{GetType().Name}";
    }

    public abstract Task ProcessAsync(TEvent message, CancellationToken cancellationToken);

    public async Task StartConsuming(CancellationToken cancellationToken)
    {
        using var consumer = _kafkaConsumerBuilder.Build(ConsumerGroupName);
        consumer.Subscribe(TopicName);

        var boundedCapacity = Math.Max(1, _kafkaOptions.ConsumerPipelineBoundedCapacity);
        var dop = Math.Max(1, _kafkaOptions.ConsumerPipelineMaxDegreeOfParallelism);

        var block = new ActionBlock<(IConsumer<string, string>, ConsumeResult<string, string>)>(
            async tuple =>
            {
                var (c, result) = tuple;
                await TryProcessAsync(c, result, cancellationToken);
                TryCommit(c, result);
            },
            new ExecutionDataflowBlockOptions
            {
                BoundedCapacity = boundedCapacity,
                MaxDegreeOfParallelism = dop,
                CancellationToken = cancellationToken
            });

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                ConsumeResult<string, string>? consumeResult = null;
                try
                {
                    consumeResult = consumer.Consume(cancellationToken);
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(ex, "Не удалось получить сообщение из топика '{TopicName}'.", TopicName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "При получении сообщения из топика '{TopicName}' произошла ошибка.", TopicName);
                }

                if (consumeResult is not null)
                {
                    await block.SendAsync((consumer, consumeResult), cancellationToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("Consumer топика '{TopicName}' отменён.", TopicName);
        }
        finally
        {
            block.Complete();
            await block.Completion;
            consumer.Close();
        }
    }

    private async Task TryProcessAsync(IConsumer<string, string> consumer, ConsumeResult<string, string> consumeResult, CancellationToken cancellationToken)
    {
        try
        {
            var message = JsonSerializer.Deserialize<TEvent>(consumeResult.Message.Value)
                ?? throw new KafkaConsumerException($"Сообщение из топика '{TopicName}' пустое.");
            await ProcessAsync(message, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка обработки сообщения из топика '{TopicName}' группой '{ConsumerGroupName}'.", TopicName, ConsumerGroupName);
            await SendToDeadLetterQueueAsync(consumeResult, cancellationToken);
            TryCommit(consumer, consumeResult);
        }
    }

    private async Task SendToDeadLetterQueueAsync(ConsumeResult<string, string> consumeResult, CancellationToken cancellationToken)
    {
        using var producer = _kafkaProducerBuilder.Build();
        var data = new { TopicName, Data = consumeResult.Message.Value };
        var message = new Message<Null, string> { Value = JsonSerializer.Serialize(data) };
        await producer.ProduceAsync($"{_standOptions.StandName}.{DeadLetterQueueTopicName}", message, cancellationToken);
    }

    private void TryCommit(IConsumer<string, string> consumer, ConsumeResult<string, string> consumeResult)
    {
        try
        {
            consumer.Commit(consumeResult);
        }
        catch (ConsumeException ex)
        {
            _logger.LogError(ex, "Не удалось закоммитить offset топика '{TopicName}'.", TopicName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка коммита топика '{TopicName}'.", TopicName);
        }
    }
}
