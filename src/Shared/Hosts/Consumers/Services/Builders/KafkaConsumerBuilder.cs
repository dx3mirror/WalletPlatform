using Confluent.Kafka;
using Microsoft.Extensions.Options;
using WalletPlatform.Shared.Runtime.Consumers.Options;

namespace WalletPlatform.Shared.Runtime.Consumers.Services.Builders;

/// <inheritdoc />
public class KafkaConsumerBuilder : IKafkaConsumerBuilder
{
    private readonly KafkaOptions _kafkaOptions;

    public KafkaConsumerBuilder(IOptions<KafkaOptions> kafkaOptions)
    {
        _kafkaOptions = kafkaOptions?.Value ?? throw new ArgumentNullException(nameof(kafkaOptions));
    }

    /// <inheritdoc />
    public IConsumer<string, string> Build(string groupId)
    {
        var config = new ClientConfig
        {
            BootstrapServers = _kafkaOptions.BootstrapServers,
            AllowAutoCreateTopics = true
        };

        if (!string.IsNullOrEmpty(_kafkaOptions.UserName))
        {
            config.SecurityProtocol = SecurityProtocol.SaslSsl;
            config.SaslMechanism = SaslMechanism.ScramSha512;
            config.SaslUsername = _kafkaOptions.UserName;
            config.SaslPassword = _kafkaOptions.Password;
            config.SslCertificateLocation = _kafkaOptions.SslCertificateLocation;
        }

        var consumerConfig = new ConsumerConfig(config)
        {
            GroupId = groupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            AllowAutoCreateTopics = true,
            FetchMinBytes = _kafkaOptions.ConsumerFetchMinBytes,
            MaxPartitionFetchBytes = _kafkaOptions.ConsumerMaxPartitionFetchBytes,
            SessionTimeoutMs = _kafkaOptions.ConsumerSessionTimeoutMs
        };

        return new ConsumerBuilder<string, string>(consumerConfig).Build();
    }
}
