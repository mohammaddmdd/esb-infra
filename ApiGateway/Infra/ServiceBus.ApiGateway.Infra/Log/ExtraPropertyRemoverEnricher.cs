using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

namespace ServiceBus.ApiGateway.Infra.Log
{
    class ExtraPropertyRemoverEnricher : ILogEventEnricher
    {
        public ExtraPropertyRemoverEnricher()
        {         
        }
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            logEvent.RemovePropertyIfPresent("TraceId");
            logEvent.RemovePropertyIfPresent("ParentId");
            logEvent.RemovePropertyIfPresent("SpanId");
            logEvent.RemovePropertyIfPresent("RequestId"); 
        }
    }
}
