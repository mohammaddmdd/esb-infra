namespace IBMProxy.Queues.HelperHandlers
{
    public interface IProxyQueueHandlerFactory
    {
        ProxyQueueHandler Create(SourceType type, IHandlerFinder handlerFinder);
    }
}
