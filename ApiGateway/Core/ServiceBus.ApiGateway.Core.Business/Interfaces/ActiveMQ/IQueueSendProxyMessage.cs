using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ
{
    public interface IQueueSendProxyMessage : IQueueBaseSendMessage
    {
        IQueueMessageInternal QueueMessage { get; set; }
        QueueExecutorZone QueueName { get; set; }
    }
}
