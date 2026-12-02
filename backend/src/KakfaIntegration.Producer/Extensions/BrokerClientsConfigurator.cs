using System.Reflection;
using System.Text.Json;
using Confluent.Kafka;
using KafkaIntegration.Shared;
using KafkaIntegration.Shared.Kakfa;
using Microsoft.Extensions.Options;
using Silverback.Messaging.Configuration;
using Silverback.Messaging.Configuration.Kafka;

namespace KakfaIntegration.Producer.Extensions;

public class BrokerClientsConfigurator(IOptions<AppSettings> settings) : IBrokerClientsConfigurator
{
    private readonly KakfaConfig kafkaConfig = settings.Value.Kafka;

    public void Configure(BrokerClientsConfigurationBuilder builder)
    {
        builder.AddKafkaClients(endpoints =>
        {
            endpoints.WithBootstrapServers(kafkaConfig.Connection.BootstrapServers);
            endpoints.WithSecurityProtocol(kafkaConfig.Connection.SecurityProtocol);
            endpoints.WithAcks(Acks.All);

            foreach (var outbound in kafkaConfig.Producers)
            {
                endpoints.AddProducer(producer =>
                {
                    producer.WithMessageSendMaxRetries(kafkaConfig.Retry.Tentativas);
                    producer.WithRetryBackoffMs(kafkaConfig.Retry.TempoEntreTentativasEmSegundos);
                    producer.WithAcks(Acks.All);
                    producer.WithMessageTimeoutMs(30000);

                    var typeMessage = KafkaClientConfigExtensions.GetMessageType(outbound.MessageType)
                        ?? throw new InvalidOperationException($"Configuração inválida: Tipo {outbound.MessageType} não encontrado.");

                    if (typeMessage is null || !typeMessage.IsClass)
                        throw new InvalidOperationException(
                            $"O tipo {nameof(producer)} precisa ser uma classe para ser usado como mensagem Kafka.");

                    var method = typeof(BrokerClientsConfigurator)
                        .GetMethod(nameof(ConfigureProducerForType), BindingFlags.NonPublic | BindingFlags.Static);

                    method!
                        .MakeGenericMethod(typeMessage)
                        .Invoke(null, [producer, outbound.Topic]);
                });
            }
        });
    }

    private static void ConfigureProducerForType<TMessage>(
        KafkaProducerConfigurationBuilder producer,
        string topicName) where TMessage : class
    {
        producer.Produce<TMessage>(endpoint => endpoint
            .ProduceTo(topicName)
            .DisableMessageValidation()
            .SerializeAsJson(serializer =>
                serializer.Configure(opt => opt.PropertyNamingPolicy = JsonNamingPolicy.CamelCase))
        );
    }
}