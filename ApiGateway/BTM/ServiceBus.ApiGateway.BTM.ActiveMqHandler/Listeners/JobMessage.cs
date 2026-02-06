using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;

namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners
{
    public class JobMessage : IMessageToHandle
    {
        public string RequestId { get; set; }
    }
}
