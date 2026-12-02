namespace KafkaIntegration.Domain.Orders.Features.CancelOrder;

public record OrderCancelledMessage(Guid OrderId)
{
    public static OrderCancelledMessage FromOrderId(Guid orderId)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentException("Order ID cannot be empty.", nameof(orderId));

        return new OrderCancelledMessage(orderId);
    }
}