using ServiceBus.ApiGateway.Core.Business.Headers;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.Business.Headers
{
    public class ApiKeySystemHeaderResolver : ISystemHeaderResolver
    {

        public string GetHeaderValue(RequestContext requestContext)
        {
            return requestContext.User.GetApiKey();
        }
    }
}