using Confluent.Kafka;
using Microsoft.Extensions.Options;
using WalletPlatform.Shared.Runtime.Consumers.Options;

namespace WalletPlatform.Shared.Runtime.Consumers.Services.Builders;

/// <inheritdoc />
public class KafkaProducerBuilder : IKafkaProducerBuilder
{
    private readonly KafkaOptions _kafkaOptions;

    public KafkaProducerBuilder(IOptions<KafkaOptions> options)
    {
        _kafkaOptions = options?.Value ?? throw new ArgumentNullException(nameof(options));
    }

    /// <inheritdoc />
    public IProducer<Null, string> Build()
    {
        var config = new ProducerConfig
        {
            BootstrapServers = _kafkaOptions.BootstrapServers,
            LingerMs = _kafkaOptions.ProducerLingerMs,
            BatchSize = _kafkaOptions.ProducerBatchSize,
            CompressionType = ParseCompressionType(_kafkaOptions.ProducerCompressionType),
            Acks = ParseAcks(_kafkaOptions.ProducerAcks),
            EnableIdempotence = _kafkaOptions.ProducerEnableIdempotence,
            MessageSendMaxRetries = _kafkaOptions.ProducerMessageSendMaxRetries
        };

        if (!string.IsNullOrEmpty(_kafkaOptions.UserName))
        {
            config.SecurityProtocol = SecurityProtocol.SaslSsl;
            config.SaslMechanism = SaslMechanism.ScramSha512;
            config.SaslUsername = _kafkaOptions.UserName;
            config.SaslPassword = _kafkaOptions.Password;
            config.SslCertificateLocation = _kafkaOptions.SslCertificateLocation;
        }

        return new ProducerBuilder<Null, string>(config).Build();
    }

    private static CompressionType ParseCompressionType(string value)
    {
        return value?.ToLowerInvariant() switch
        {
            "gzip" => CompressionType.Gzip,
            "snappy" => CompressionType.Snappy,
            "lz4" => CompressionType.Lz4,
            "zstd" => CompressionType.Zstd,
            _ => CompressionType.None
        };
    }

    private static Acks ParseAcks(string value)
    {
        return value?.ToLowerInvariant() switch
        {
            "0" => Acks.None,
            "1" => Acks.Leader,
            "all" or "-1" => Acks.All,
            _ => Acks.Leader
        };
    }
}
