using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Net.Http;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Interface
{
    public interface IRequestBuilder
    {
        void BuildHttpRequestMessage(DispatcherMessageHttpReq dispatcherMessage,IRedirectRequestHelper redirectRequestHelper, HttpRequestMessage requestMessage);
        HttpRequestMessage CreateHttpRequest(DispatcherMessageHttpReq dispatcherMessage, IRedirectRequestHelper redirectRequestHelper);

    }
}
