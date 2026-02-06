using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler
{
    public interface IActiveMqHandler
    {
        Task<ResponseMessage> SendingToQueueWaitForResponse(IQueueSendProxyMessage model);
        IQueueSendProxyMessage CreateActiveMqProxyMessage(string reqId, QueueExecutorZone queueName, string model);
        Task<bool> ReplyResponseToQueue(QueueResponse model);

        Task<bool> SendToQueue(BatchTransaction batchTransaction, QueueExecutorZone queueName);
        Task<bool> SendToQueue(SmallQueueMessage message);
    }
}
