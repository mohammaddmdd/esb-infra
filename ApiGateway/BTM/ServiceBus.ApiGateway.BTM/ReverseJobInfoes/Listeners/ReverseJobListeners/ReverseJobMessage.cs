using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;

namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.ReverseJobListeners
{
    public class ReverseJobMessage: IMessageToHandle 
    {
        public string TransactionId { get; set; }
    }
}
