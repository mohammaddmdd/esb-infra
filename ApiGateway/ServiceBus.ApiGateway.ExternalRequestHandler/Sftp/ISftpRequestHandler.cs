using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Sftp
{
    public interface ISftpRequestHandler
    {
        Task<ResponseMessage> ProcessSftpRequest(ExternalRequestModel sameRequestModel);
    }
}
