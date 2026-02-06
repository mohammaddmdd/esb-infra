using ServiceBus.ApiGateway.Core.Business.Headers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.Business.Headers
{
    public class RequestIdSystemHeaderResolver : ISystemHeaderResolver
    {

        public string GetHeaderValue(RequestContext requestContext)
        {
            return requestContext.Request.Headers.GetValue("RequestGUID").ToString();
        }
    }
}