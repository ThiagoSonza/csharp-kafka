namespace KafkaIntegration.Shared.Kakfa;

public record KafkaInboundConfig(string? Topic, string MessageType, int? AutoOffsetReset);