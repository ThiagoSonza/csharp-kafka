using System.Reflection;
using KafkaIntegration;
using KafkaIntegration.Domain.Shared;

namespace KakfaIntegration.Producer.Extensions;

public static class EndpointSetup
{
    public static void MapEndpoints(this WebApplication app)
    {
        Assembly assembly = typeof(KafkaIntegrationAssembly).Assembly;

        var classes = assembly.DefinedTypes.Where(type => typeof(IEndPoint).IsAssignableFrom(type) &&
                                            type.IsAbstract == false &&
                                            type.IsInterface == false)
                                            .Select(s => Activator.CreateInstance(s) as IEndPoint);

        foreach (var endpoint in classes)
            endpoint?.MapEndpoint(app);
    }
}