using Serilog.Core;
using Serilog.Events;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System.Linq;

namespace ServiceBus.ApiGateway.Infra.Log
{
    public class InProcessRequestIdEnricher : ILogEventEnricher
    {
        private readonly RequestContext _requestContext;

        public InProcessRequestIdEnricher(RequestContext requestContext)
        {
            this._requestContext = requestContext;
        }
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            if (!logEvent.Properties.Any(p => p.Key == Core.Business.Constants.RequestId))
            {
                var prop = propertyFactory.CreateProperty(Core.Business.Constants.RequestId, _requestContext.Request.Headers["RequestGUID"].ToSafeString());
                logEvent.AddOrUpdateProperty(prop);
            }
        }
    }
}
