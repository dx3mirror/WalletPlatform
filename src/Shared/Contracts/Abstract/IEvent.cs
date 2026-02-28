namespace WalletPlatform.Shared.Contracts.Abstract;

/// <summary>
/// Маркер интеграционного события (для Kafka, MessageSender и т.д.).
/// </summary>
public interface IEvent
{
    Guid EventId { get; }
    DateTimeOffset OccurredAtUtc { get; }
}
