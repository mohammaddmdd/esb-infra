using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.Core.Business.Headers
{
    public interface ISystemHeaderResolver
    {
        string GetHeaderValue(RequestContext requestContext);
    }
}