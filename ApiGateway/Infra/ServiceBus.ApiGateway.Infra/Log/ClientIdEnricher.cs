using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;
using System.Security.Claims;

namespace ServiceBus.ApiGateway.Infra.Log
{
    public class ClientIdEnricher : ILogEventEnricher
    {
        private readonly IHttpContextAccessor _callContextOwinContextAccessor;

        public ClientIdEnricher(IHttpContextAccessor callContextOwinContextAccessor)
        {
            _callContextOwinContextAccessor = callContextOwinContextAccessor;
        }

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            string clientId = "";

            if (_callContextOwinContextAccessor?.HttpContext?.User?.Identity is ClaimsIdentity claimsIdentity)
                clientId = claimsIdentity.FindFirstValue(Core.Business.Constants.Claims.ClientId);

            var clientIdLogInfo = propertyFactory.CreateProperty(Core.Business.Constants.ClientId, clientId);
            logEvent.AddPropertyIfAbsent(clientIdLogInfo);
        }
    }
}
