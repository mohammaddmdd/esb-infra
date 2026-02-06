using Microsoft.AspNetCore.Http;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.Infra.Handlers.Interface
{
    public interface IHeadersHandler
    {
        Dictionary<string, string[]> ComputeRequestHeaders(RequestResponseModel requestResponse, RequestContext request);
    }
}
