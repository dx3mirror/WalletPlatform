using Microsoft.Extensions.Logging;
using WalletPlatform.Shared.Runtime.Consumers.Services.Consumers;

namespace WalletPlatform.Shared.Runtime.Consumers.Services.Managers;

/// <inheritdoc />
public class KafkaMessageConsumerManager : IKafkaMessageConsumerManager
{
    private readonly IEnumerable<IKafkaTopicConsumer> _consumers;
    private readonly ILogger<KafkaMessageConsumerManager> _logger;

    public KafkaMessageConsumerManager(
        IEnumerable<IKafkaTopicConsumer> consumers,
        ILogger<KafkaMessageConsumerManager> logger)
    {
        _consumers = consumers ?? throw new ArgumentNullException(nameof(consumers));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public void StartConsumers(CancellationToken cancellationToken)
    {
        _ = StartConsumersAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task StartConsumersAsync(CancellationToken cancellationToken)
    {
        var list = _consumers.ToList();
        if (list.Count == 0)
        {
            return;
        }

        var tasks = list.Select(consumer => RunConsumerAsync(consumer, cancellationToken));
        await Task.WhenAll(tasks);
    }

    private async Task RunConsumerAsync(IKafkaTopicConsumer consumer, CancellationToken cancellationToken)
    {
        try
        {
            await consumer.StartConsuming(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Consumer {Topic} ({Group}) остановлен по отмене.", consumer.TopicName, consumer.ConsumerGroupName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Consumer {Topic} ({Group}) завершился с ошибкой.", consumer.TopicName, consumer.ConsumerGroupName);
            throw;
        }
    }
}
