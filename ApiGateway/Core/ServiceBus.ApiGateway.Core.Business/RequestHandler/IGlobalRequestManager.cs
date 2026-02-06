using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.RequestHandler
{
    public interface IGlobalRequestManager
    {
        Task<ResponseMessage> SendRequestAsync(HttpRequestMessage httpRequest, TimeSpan timeout);
    }
}
