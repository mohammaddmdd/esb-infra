using Microsoft.AspNetCore.Http;
using ServiceBus.ApiGateway.Core.Business.Headers;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;


namespace ServiceBus.ApiGateway.Business.Headers
{
    public class ClientIpSystemHeaderResolver : ISystemHeaderResolver
    {
        private readonly IClientIpUtil _clientIpUtil;
        private readonly IHttpContextAccessor _requestContextAccessor;

        public ClientIpSystemHeaderResolver(IClientIpUtil clientIpUtil, IHttpContextAccessor requestContextAccessor)
        {
            _clientIpUtil = clientIpUtil;
            _requestContextAccessor = requestContextAccessor;
        }

        public string GetHeaderValue(RequestContext requestContext) => _clientIpUtil.GetIp(requestContext, SystemSettings.RequestManagerOptions.ForwardIpHeader);
    }
}