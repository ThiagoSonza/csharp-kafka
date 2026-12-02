using KafkaIntegration.Domain.Shared;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Silverback.Messaging.Publishing;

namespace KafkaIntegration.Domain.Orders.Features.CreateOrder;

public class CreateOrderEndpoint : IEndPoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("create-order", async (
            [FromBody] CreateOrderRequest request,
            [FromServices] ILogger<CreateOrderEndpoint> logger,
            [FromServices] IPublisher publisher,
            CancellationToken cancellationToken) =>
            {
                var orderCreatedMessage = OrderCreatedMessage.FromOrder(request);
                await publisher.PublishAsync(orderCreatedMessage, cancellationToken);

                logger.LogInformation("Order created with ID: {OrderId}", orderCreatedMessage.OrderId);
                return Results.Ok($"Order created with ID: {orderCreatedMessage.OrderId}");
            })
            .WithTags("Create Order")
            .WithName("CreateOrder")
            .WithDescription("Endpoint for creating a new order")
            .WithSummary("Creates a new order with the provided details")
            .AllowAnonymous()
            .Produces<string>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
    }
}