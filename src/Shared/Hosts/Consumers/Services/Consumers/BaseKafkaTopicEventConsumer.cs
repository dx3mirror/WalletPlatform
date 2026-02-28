namespace WalletPlatform.Shared.Runtime.Consumers.Services.Consumers
{
    /// <summary>
    /// Обработчик событий.
    /// </summary>
    public class BaseKafkaTopicEventConsumer
    {
        /// <summary>
        /// Максимальное количество попыток.
        /// </summary>
        protected static readonly int MaxAttempts = 3;

        /// <summary>
        /// Header с количеством попыток.
        /// </summary>
        protected static readonly string AttemptHeader = "x-attempts";

        /// <summary>
        /// Название топика с мертвыми очередями.
        /// </summary>
        protected static readonly string DeadLetterQueueTopicName = "dead.letter.queue.topic";

        /// <summary>
        /// Конструктор.
        /// </summary>
        protected BaseKafkaTopicEventConsumer()
        {
        }
    }
}
