using Silverback.Configuration;
using Silverback.Messaging.Configuration;

namespace KakfaIntegration.Producer.Extensions;

public static class KafkaSetup
{
    public static IServiceCollection AddKafka(this IServiceCollection services)
    {
        services
            .AddSilverback()
            .WithConnectionToMessageBroker(options => options.AddKafka())
            .AddBrokerClientsConfigurator<BrokerClientsConfigurator>();

        return services;
    }
}