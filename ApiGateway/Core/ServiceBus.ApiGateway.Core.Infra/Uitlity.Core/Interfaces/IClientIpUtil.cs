using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces
{
    public interface IClientIpUtil
    {
        string GetIp(RequestContext context, string forwardedIpHeader);
    }
}