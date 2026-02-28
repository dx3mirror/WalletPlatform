using System.Text.Json;
using Confluent.Kafka;
using WalletPlatform.Shared.Contracts.Abstract;
using WalletPlatform.Shared.Runtime.Consumers.Services.Builders;

namespace WalletPlatform.Shared.Runtime.Consumers.Services.MessageSender;

/// <inheritdoc />
public class MessageSenderService : IMessageSenderService, IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private readonly Lazy<IProducer<Null, string>> _producer;

    public MessageSenderService(IKafkaProducerBuilder kafkaProducerBuilder)
    {
        _producer = new Lazy<IProducer<Null, string>>(kafkaProducerBuilder.Build);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing && _producer.IsValueCreated)
        {
            _producer.Value.Flush(TimeSpan.FromSeconds(10));
            _producer.Value.Dispose();
        }
    }

    /// <inheritdoc />
    public async Task SendAsync<TEvent>(TEvent @event, CancellationToken cancellationToken) where TEvent : class, IEvent
    {
        var topic = GetTopicName<TEvent>();
        var json = JsonSerializer.Serialize(@event, JsonOptions);
        var message = new Message<Null, string> { Value = json };
        await _producer.Value.ProduceAsync(topic, message, cancellationToken);
    }

    /// <inheritdoc />
    public async Task SendBatchAsync<TEvent>(IReadOnlyList<TEvent> events, CancellationToken cancellationToken) where TEvent : class, IEvent
    {
        if (events.Count == 0)
        {
            return;
        }

        var topic = GetTopicName<TEvent>();
        var producer = _producer.Value;

        for (var i = 0; i < events.Count && !cancellationToken.IsCancellationRequested; i++)
        {
            var json = JsonSerializer.Serialize(events[i], JsonOptions);
            var message = new Message<Null, string> { Value = json };
            await producer.ProduceAsync(topic, message, cancellationToken);
        }

        producer.Flush(TimeSpan.FromSeconds(30));
    }

    /// <inheritdoc />
    public async Task SendToTopicAsync(string topic, string payload, CancellationToken cancellationToken)
    {
        var normalizedTopic = (topic ?? string.Empty).ToLowerInvariant();
        var message = new Message<Null, string> { Value = payload };
        await _producer.Value.ProduceAsync(normalizedTopic, message, cancellationToken);
    }

    private static string GetTopicName<TEvent>() where TEvent : IEvent =>
        typeof(TEvent).FullName!.ToLowerInvariant();
}
