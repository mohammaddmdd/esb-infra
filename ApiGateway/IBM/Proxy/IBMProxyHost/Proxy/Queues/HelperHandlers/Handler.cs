using IBMProxy.Queues;

namespace IBMProxy.Queues.HelperHandlers
{
    public record Handler(string serviceName, string QueueName, SourceType SourceType, ProxyQueueHandler ProxyHandler);
}
