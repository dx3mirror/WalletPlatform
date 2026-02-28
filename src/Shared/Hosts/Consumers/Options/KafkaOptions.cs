using WalletPlatform.Shared.Contracts.Options;

namespace WalletPlatform.Shared.Runtime.Consumers.Options;

/// <summary>
/// Настройки Kafka: подключение и тюнинг для big data и low latency.
/// </summary>
[ConfigurationOptions("Kafka")]
public class KafkaOptions
{
    /// <summary>
    /// Bootstrap-серверы (например, broker:9092).
    /// </summary>
    public string BootstrapServers { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор группы консьюмера.
    /// </summary>
    public string ConsumerGroupId { get; set; } = string.Empty;

    /// <summary>
    /// Логин (SASL).
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Пароль (SASL).
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Путь к сертификату (SASL/SSL).
    /// </summary>
    public string SslCertificateLocation { get; set; } = "/usr/local/share/ca-certificates/Yandex/YandexInternalRootCA.crt";

    #region Producer (big data + low latency)

    /// <summary>
    /// Задержка перед отправкой батча (мс). 0 — минимальная задержка, 1–5 — батчинг для throughput.
    /// </summary>
    public int ProducerLingerMs { get; set; } = 1;

    /// <summary>
    /// Размер батча в байтах. Больше — выше throughput, больше память.
    /// </summary>
    public int ProducerBatchSize { get; set; } = 16_384;

    /// <summary>
    /// Тип сжатия: none, gzip, snappy, lz4, zstd.
    /// </summary>
    public string ProducerCompressionType { get; set; } = "lz4";

    /// <summary>
    /// Количество подтверждений: 0, 1, all (-1). all — надёжность, 1 — баланс, 0 — макс. throughput.
    /// </summary>
    public string ProducerAcks { get; set; } = "1";

    /// <summary>
    /// Идемпотентный продюсер (exactly-once, выше latency).
    /// </summary>
    public bool ProducerEnableIdempotence { get; set; } = false;

    /// <summary>
    /// Буфер памяти продюсера (байт). Больше — выше throughput при всплесках.
    /// </summary>
    public int ProducerMessageSendMaxRetries { get; set; } = 3;

    #endregion

    #region Consumer (big data + low latency)

    /// <summary>
    /// Минимум байт за один fetch. Больше — меньше round-trips, выше latency при малой нагрузке.
    /// </summary>
    public int ConsumerFetchMinBytes { get; set; } = 1;

    /// <summary>
    /// Макс. ожидание fetch (мс). Низкое — low latency, высокое — throughput.
    /// </summary>
    public int ConsumerFetchMaxWaitMs { get; set; } = 500;

    /// <summary>
    /// Макс. байт на партицию за fetch. Big data — увеличить (например 1–4 MB).
    /// </summary>
    public int ConsumerMaxPartitionFetchBytes { get; set; } = 1_048_576;

    /// <summary>
    /// Таймаут сессии консьюмера (мс).
    /// </summary>
    public int ConsumerSessionTimeoutMs { get; set; } = 10_000;

    /// <summary>
    /// Макс. число сообщений за один poll (batch consume). Big data — 500–5000.
    /// </summary>
    public int ConsumerMaxPollRecords { get; set; } = 500;

    /// <summary>
    /// Dataflow: ограничение буфера (backpressure). Consume приостанавливается при заполнении.
    /// </summary>
    public int ConsumerPipelineBoundedCapacity { get; set; } = 500;

    /// <summary>
    /// Dataflow: степень параллелизма обработки. 1 — порядок и commit по offset сохраняются.
    /// </summary>
    public int ConsumerPipelineMaxDegreeOfParallelism { get; set; } = 1;

    #endregion
}
