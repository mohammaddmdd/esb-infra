using System.Threading.Tasks;
using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ
{
    public interface IActiveMQInternalHandler
    {
        Task<bool> SendTrxToQueue(IQueueSendTrxMessage model);
        Task<bool> SendRangeTrxToQueue(IQueueSendRangeTrxMessage model, MsgPriority Priority = MsgPriority.Normal);
        //Task<bool> RetrySendToQueue(ITextMessage message, ActiveMqQueueName queueName, string reqId = "", long delay = 0);
        Task<bool> SendToQueue(BatchTransaction batchTransaction, QueueExecutorZone queueName, MsgPriority priority = MsgPriority.Normal);
        Task<bool> SendToQueue(string message, QueueExecutorZone queueName, string requestId, int retryCount = 0, MsgPriority priority = MsgPriority.Normal);


        Task<(string Response, long ResponseTime)> SendToQueueSync(IQueueSendProxyMessage model);
        Task<bool> SendToQueueAsync(IQueueSendProxyMessage model);
        Task<bool> ReplyToQueue(IQueueReplyMessage model);
        Task<bool> SendToQueue(ITextMessage message, QueueExecutorZone queueName, string reqId = "");
        IDestination DestinationQueue(string queueName);

    }
}
