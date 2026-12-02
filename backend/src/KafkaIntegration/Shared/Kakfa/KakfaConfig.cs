namespace KafkaIntegration.Shared.Kakfa;

public record KakfaConfig(
    KafkaConnectionConfig Connection,
    KafkaRetryConfig Retry,
    IEnumerable<KafkaInboundConfig> Consumers = null!,
    IEnumerable<KafkaOutboundConfig> Producers = null!);