using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;

namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners
{
    public interface IScopeLifeCycleMessageHandler<TMessageToHandle> where TMessageToHandle : IMessageToHandle
    {
        Task HandleAsync(TMessageToHandle toHandle, int retryCount = 0, string exQname = "");
    }
}
