using Microsoft.Extensions.Caching.Memory;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.RequestHandlers
{
    public interface IRequestHandler
    {
        Task<ResponseMessage> ProcessRequest(ExternalRequestModel model);
    }
}
