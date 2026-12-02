using Microsoft.AspNetCore.Routing;

namespace KafkaIntegration.Domain.Shared;

public interface IEndPoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}