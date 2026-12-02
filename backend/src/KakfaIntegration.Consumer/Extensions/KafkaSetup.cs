using KakfaIntegration.Consumer.Consumers.Order;
using Silverback.Configuration;
using Silverback.Messaging.Configuration;

namespace KakfaIntegration.Consumer.Extensions;

public static class KafkaSetup
{
    public static IServiceCollection AddKafka(this IServiceCollection services)
    {
        services
            .AddSilverback()
            .WithConnectionToMessageBroker(options => options.AddKafka())
            .AddBrokerClientsConfigurator<BrokerClientsConfigurator>()
            .AddScopedSubscriber<OrderCreatedSubscriber>()
            .AddScopedSubscriber<OrderCancelledSubscriber>();

        return services;
    }
}