using System.Threading.Tasks;
using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Interface
{
    public interface IActiveMqHandler
    {
        Task<(bool, BatchTransaction)> AddTrxToQueue(DispatcherMessageHttpReq requestModel, string responseMessage);
        Task<bool> ReplyResponseToQueue(IActiveMqProcessMessage responseModel);
        bool SendToExternalQueueAsync(IQueueSendExternalMessage model);
        Task<bool> SendToExternalQueueSync(IQueueSendExternalMessage model, SmallExternalRequestModel smallModel = null);
        IDestination GetDestinationReply(string queueName);

        Task<IQueueReplyMessage> ReplyResponseToQueue(IQueueReplyMessage queueReplyMessage);

    }
}
