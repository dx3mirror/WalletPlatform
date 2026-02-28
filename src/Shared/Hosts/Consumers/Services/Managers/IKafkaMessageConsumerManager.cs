namespace WalletPlatform.Shared.Runtime.Consumers.Services.Managers;

/// <summary>
/// Менеджер запуска Kafka consumer'ов.
/// </summary>
public interface IKafkaMessageConsumerManager
{
    /// <summary>
    /// Запускает consumer'ы в фоне (fire-and-forget). Исключения логируются.
    /// </summary>
    void StartConsumers(CancellationToken cancellationToken);

    /// <summary>
    /// Запускает consumer'ы и возвращает Task, завершающийся при отмене или падении всех консьюмеров. Для graceful shutdown — await до отмены токена.
    /// </summary>
    Task StartConsumersAsync(CancellationToken cancellationToken);
}
