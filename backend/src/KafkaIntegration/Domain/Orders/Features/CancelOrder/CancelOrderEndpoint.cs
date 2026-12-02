using KafkaIntegration.Domain.Shared;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Silverback.Messaging.Publishing;

namespace KafkaIntegration.Domain.Orders.Features.CancelOrder;

public class CancelOrderEndpoint : IEndPoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("cancel-order/{orderId}", async (
            [FromRoute] Guid orderId,
            [FromServices] ILogger<CancelOrderEndpoint> logger,
            [FromServices] IPublisher publisher,
            CancellationToken cancellationToken) =>
            {
                var orderCancelledMessage = OrderCancelledMessage.FromOrderId(orderId);
                await publisher.PublishAsync(orderCancelledMessage, cancellationToken);

                logger.LogInformation("Order cancelled with ID: {OrderId}", orderCancelledMessage.OrderId);
                return Results.Ok($"Order cancelled with ID: {orderCancelledMessage.OrderId}");
            })
            .WithTags("Cancel Order")
            .WithName("CancelOrder")
            .WithDescription("Endpoint for canceling an order")
            .WithSummary("Cancel an order by providing the order ID")
            .AllowAnonymous()
            .Produces<string>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
    }
}