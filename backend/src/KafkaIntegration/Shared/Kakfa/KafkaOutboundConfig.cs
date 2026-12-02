namespace KafkaIntegration.Shared.Kakfa;

public record KafkaOutboundConfig(string? Topic, string MessageType, int? AutoOffsetReset);