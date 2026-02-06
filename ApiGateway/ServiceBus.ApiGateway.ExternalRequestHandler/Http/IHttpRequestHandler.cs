using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Http
{
    public interface IHttpRequestHandler
    {
        Task<ResponseMessage> ProcessHttpRequest(ExternalRequestModel sameRequestModel);
        Task<T> ProcessHttpRequest<T>(DispatcherMessageHttpReq dispatcherMessage) where T : class;
    }
}
