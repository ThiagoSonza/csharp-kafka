namespace KafkaIntegration.Domain.Orders.Features.CreateOrder;

public record CreateOrderRequest(string Description, decimal Price, int Quantity, string CustomerId);