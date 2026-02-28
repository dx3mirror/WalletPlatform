using Confluent.Kafka;

namespace WalletPlatform.Shared.Runtime.Consumers.Services.Builders
{
    /// <summary>
    /// Сборщик consumer'а.
    /// </summary>
    public interface IKafkaConsumerBuilder
    {
        /// <summary>
        /// Собирает consumer.
        /// </summary>
        /// <param name="groupId">Идентификатор группы.</param>
        /// <returns>Обработчик.</returns>
        IConsumer<string, string> Build(string groupId);
    }
}
