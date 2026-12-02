using KafkaIntegration.Shared.Kakfa;
using KafkaIntegration.Shared.Telemetry;

namespace KafkaIntegration.Shared;

public record AppSettings
{
    public TelemetryConfig Telemetry { get; init; } = default!;
    public KakfaConfig Kafka { get; init; } = default!;
}