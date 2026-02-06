using System.Threading.Tasks;
using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.DB
{
    public interface IDbRequestHandler
    {
        Task<ResponseMessage> ProcessDbRequest(ExternalRequestModel sameRequestModel);
    }
}
