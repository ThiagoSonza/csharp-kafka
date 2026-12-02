namespace KafkaIntegration.Shared.Kakfa;

public record KafkaRetryConfig(int Tentativas, int TempoEntreTentativasEmSegundos);