namespace KafkaIntegration.Domain.Orders.Features.CreateOrder;

public record OrderCreatedMessage(Guid OrderId, string Description, decimal Price, int Quantity, string CustomerId)
{
    public static OrderCreatedMessage FromOrder(CreateOrderRequest order)
    {
        return new OrderCreatedMessage(
            Guid.NewGuid(),
            order.Description,
            order.Price,
            order.Quantity,
            order.CustomerId);
    }
}