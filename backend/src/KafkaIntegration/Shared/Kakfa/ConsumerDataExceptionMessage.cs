namespace KafkaIntegration.Shared.Kakfa;

public record ConsumerDataExceptionMessage(object? Message, string Exception, string Trace);