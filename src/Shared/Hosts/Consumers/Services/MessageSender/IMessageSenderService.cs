using WalletPlatform.Shared.Contracts.Abstract;

namespace WalletPlatform.Shared.Runtime.Consumers.Services.MessageSender;

/// <summary>
/// Сервис отправки сообщений в Kafka (single + batch, big data / low latency).
/// </summary>
public interface IMessageSenderService
{
    /// <summary>
    /// Отправляет одно событие. Батчинг по LingerMs на стороне продюсера.
    /// </summary>
    Task SendAsync<TEvent>(TEvent @event, CancellationToken cancellationToken) where TEvent : class, IEvent;

    /// <summary>
    /// Отправляет батч событий одним вызовом; один Flush в конце для минимальной задержки.
    /// </summary>
    Task SendBatchAsync<TEvent>(IReadOnlyList<TEvent> events, CancellationToken cancellationToken) where TEvent : class, IEvent;

    /// <summary>
    /// Отправляет сырой payload в топик (для Outbox: topic = message.Type, value = message.Payload).
    /// </summary>
    Task SendToTopicAsync(string topic, string payload, CancellationToken cancellationToken);
}
