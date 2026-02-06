
namespace IBMProxy.Queues.HelperHandlers
{
    public interface IHandlerFinder
    {
        //ProxyQueueHandler Find(string queuename, string serviceName, SourceType SourceType);
        ProxyQueueHandler Find(string serviceName);

		void Bootstrap();
    }
}
