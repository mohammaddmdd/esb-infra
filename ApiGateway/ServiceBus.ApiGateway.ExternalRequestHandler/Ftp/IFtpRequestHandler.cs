using System.Threading.Tasks;
using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Ftp
{
    public interface IFtpRequestHandler
    {
        Task<ResponseMessage> ProcessFtpRequest(ExternalRequestModel sameRequestModel);
    }
}
