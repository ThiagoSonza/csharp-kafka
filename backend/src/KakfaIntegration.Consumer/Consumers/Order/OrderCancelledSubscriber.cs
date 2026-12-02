namespace KakfaIntegration.Consumer.Consumers.Order;

public class OrderCancelledSubscriber(ILogger<OrderCancelledSubscriber> logger)
{
    public async Task OnMessageReceivedAsync(OrderCancelledMessage order, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Received OrderCancelled message: {usuarioMessage}", order);
        await Task.CompletedTask;
    }
}

public record OrderCancelledMessage(Guid OrderId);