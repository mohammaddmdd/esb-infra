using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Queue
{
    public interface IQueueRequestHandler
    {
        Task<ResponseMessage> ProcessQueueRequest(ExternalRequestModel sameRequestModel);
    }
}
