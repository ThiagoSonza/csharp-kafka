namespace KakfaIntegration.Consumer.Consumers.Order;

public class OrderCreatedSubscriber(ILogger<OrderCreatedSubscriber> logger)
{
    public async Task OnMessageReceivedAsync(OrderCreatedMessage order, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Received OrderCreated message: {usuarioMessage}", order);
        await Task.CompletedTask;
    }
}

public record OrderCreatedMessage(Guid OrderId, string Description, decimal Price, int Quantity, string CustomerId);