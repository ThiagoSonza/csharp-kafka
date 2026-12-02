using Confluent.Kafka;

namespace KafkaIntegration.Shared.Kakfa;

public record KafkaConnectionConfig(
    string BootstrapServers,
    string GroupId,
    SecurityProtocol SecurityProtocol,
    string? Username,
    string? Password);