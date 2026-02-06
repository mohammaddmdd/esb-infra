//using System.Threading.Tasks;
//using Apache.NMS;
//using ServiceBus.ApiGateway.Core.Business.Enums;
//using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
//using ServiceBus.ApiGateway.Core.Business.MessageQueue;

//namespace ServiceBus.ApiGateway.BTS.InterFace
//{
//    public interface IActiveMqHandler
//    {
//        Task<ResponseMessage> SendingToQueueWaitForResponse(IQueueSendProxyMessage model);
//        IQueueSendProxyMessage CreateActiveMqProxyMessage(string reqId, ActiveMqQueueName queueName, string model);
//        //Task<bool> RetrySendingToQueue(ITextMessage message, ActiveMqQueueName queueName, string reqId = "", long delay = 0);
//        Task<bool> SendingToQueue(ITextMessage message, ActiveMqQueueName queueName, string reqId = "");
//    }
//}
