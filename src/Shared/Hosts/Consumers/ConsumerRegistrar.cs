using WalletPlatform.Shared.Runtime.Consumers.Options;
using WalletPlatform.Shared.Runtime.Consumers.Services.Builders;
using WalletPlatform.Shared.Runtime.Consumers.Services.MessageSender;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace WalletPlatform.Shared.Runtime.Consumers
{
    /// <summary>
    /// Регистрация компонентов Kafka producers/consumers.
    /// </summary>
    public static class ConsumerRegistrar
    {
        /// <summary>
        /// Регистрирует сервисы для отправителя.
        /// </summary>
        /// <param name="services">Сервисы.</param>
        /// <param name="configuration">Конфигурация (секция "Kafka" для KafkaOptions).</param>
        /// <returns>Сервисы.</returns>
        public static IServiceCollection AddProducerServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<KafkaOptions>(configuration.GetSection("Kafka"));
            services.AddTransient<IKafkaProducerBuilder, KafkaProducerBuilder>();
            services.AddScoped<IMessageSenderService, MessageSenderService>();

            return services;
        }

        /// <summary>
        /// Регистрирует сервисы для получателя.
        /// </summary>
        /// <param name="services">Сервисы.</param>
        /// <returns>Сервисы.</returns>
        public static IServiceCollection AddConsumerServices(this IServiceCollection services)
        {
            return services;
        }
    }
}
