namespace KakfaIntegration.Producer.Extensions;

public static class KafkaClientConfigExtensions
{
    public static Type? GetMessageType(string typeName)
    {
        return AppDomain.CurrentDomain
            .GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => string.Equals(t.Name, typeName, StringComparison.OrdinalIgnoreCase));
    }
}