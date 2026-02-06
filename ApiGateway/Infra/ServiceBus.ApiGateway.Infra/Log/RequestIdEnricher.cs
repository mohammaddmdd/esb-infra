using Serilog.Core;
using Serilog.Events;
using System;
using System.Linq;

namespace ServiceBus.ApiGateway.Infra.Log
{
    public class RequestIdEnricher : ILogEventEnricher
    {

        public RequestIdEnricher()
        {
        }

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            string requestId = string.Empty;
            if (!logEvent.Properties.Any(p => p.Key == Core.Business.Constants.RequestId))
            {
                requestId = new Guid().ToString();
            }

            var requestIdLogInfo = propertyFactory.CreateProperty(Core.Business.Constants.RequestId, requestId);
            logEvent.AddPropertyIfAbsent(requestIdLogInfo);
        }
    }
}
