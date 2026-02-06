using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Mail
{
    public interface IMailRequestHandler
    {
        Task<ResponseMessage> ProcessMailRequest(ExternalRequestModel sameRequestModel);
    }
}
