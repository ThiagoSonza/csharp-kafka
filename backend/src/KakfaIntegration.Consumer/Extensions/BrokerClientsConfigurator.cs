using System.Text.Json;
using Confluent.Kafka;
using KafkaIntegration.Shared;
using KafkaIntegration.Shared.Kakfa;
using Microsoft.Extensions.Options;
using Silverback.Messaging.Configuration;

namespace KakfaIntegration.Consumer.Extensions;

public class BrokerClientsConfigurator(IOptions<AppSettings> settings) : IBrokerClientsConfigurator
{
    private const int CARACTERES_MAXIMO_EXCEPTION = 1000;
    private readonly KakfaConfig kafkaConfig = settings.Value.Kafka;

    public void Configure(BrokerClientsConfigurationBuilder builder)
    {
        builder.AddKafkaClients(endpoints =>
        {
            endpoints.WithBootstrapServers(kafkaConfig.Connection.BootstrapServers);
            endpoints.WithSecurityProtocol(kafkaConfig.Connection.SecurityProtocol);
            endpoints.WithAcks(Acks.All);

            foreach (var inbound in kafkaConfig.Consumers)
            {
                endpoints.AddConsumer(consumer =>
                {
                    var topic = inbound.Topic!;
                    var topicError = $"{topic}-ERROR";

                    endpoints.AddProducer(producer => producer
                        .Produce<ConsumerDataExceptionMessage>(endpoint => endpoint
                            .ProduceTo(topicError)
                            .DisableMessageValidation()));

                    consumer.Consume(consumer => consumer
                        .ConsumeFrom(topic)
                        .DisableMessageValidation()

                        .DeserializeJson(deserializer => deserializer
                            .UseModel(GetMessageType(inbound.MessageType)!)
                            .Configure(configDeserialize =>
                            {
                                configDeserialize.PropertyNameCaseInsensitive = true;
                                configDeserialize.AllowTrailingCommas = true;
                                configDeserialize.ReadCommentHandling = JsonCommentHandling.Skip;
                            }))

                        .OnError(policy => policy
                            .Stop(stop => stop.Exclude<Exception>())

                            .ThenRetry(kafkaConfig.Retry.Tentativas, policy =>
                            {
                                policy.WithInterval(TimeSpan.FromSeconds(kafkaConfig.Retry.TempoEntreTentativasEmSegundos));
                                policy.ApplyTo<ApplicationException>();
                            })

                            .ThenMoveTo(topicError, policy =>
                            {
                                policy.Transform((transformAction, exception) =>
                                {
                                    var stackTraceSerializada = JsonSerializer.Serialize(exception.StackTrace);
                                    var messageSerializada = JsonSerializer.Serialize(exception.Message);

                                    var message = new ConsumerDataExceptionMessage(
                                        Message: transformAction?.Message?.ToString(),
                                        Trace: stackTraceSerializada.Length > CARACTERES_MAXIMO_EXCEPTION
                                            ? stackTraceSerializada[..CARACTERES_MAXIMO_EXCEPTION]
                                            : stackTraceSerializada,
                                        Exception: messageSerializada.Length > CARACTERES_MAXIMO_EXCEPTION
                                            ? messageSerializada[..CARACTERES_MAXIMO_EXCEPTION]
                                            : messageSerializada);

                                    transformAction?.CloneReplacingMessage(message);
                                });
                            })

                            .ThenSkip()
                        )
                    )
                    .WithGroupId(kafkaConfig.Connection.GroupId)
                    .WithAutoOffsetReset((AutoOffsetReset)inbound.AutoOffsetReset!);
                });
            }
        });
    }

    private static Type? GetMessageType(string typeName)
    {
        return AppDomain.CurrentDomain
            .GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => string.Equals(t.Name, typeName, StringComparison.OrdinalIgnoreCase));
    }
}