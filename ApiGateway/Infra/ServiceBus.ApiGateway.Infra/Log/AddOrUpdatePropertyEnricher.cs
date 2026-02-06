using Serilog.Core;
using Serilog.Events;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Linq;

namespace ServiceBus.ApiGateway.Infra.Log
{
    public class AddOrUpdatePropertyEnricher : ILogEventEnricher
    {
        public string PropName { get; set; }
        public string Value { get; set; }
        public AddOrUpdatePropertyEnricher(string propName, string value)
        {
            PropName = propName;
            Value = value;
        }


        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var requestPathLogInfo = propertyFactory.CreateProperty(PropName, Value);
            logEvent.AddOrUpdateProperty(requestPathLogInfo);
        }
    }
}
