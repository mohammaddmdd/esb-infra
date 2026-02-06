using Serilog.Core;
using Serilog.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.QueueProvider.Models
{
    public class InProcessRequestIdAmqEnricher : ILogEventEnricher
    {
        public string ReqId { get; set; }
        public string Value { get; set; }
        public InProcessRequestIdAmqEnricher(string reqId, string value)
        {
            ReqId = reqId;
            Value = value;
        }

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var prop = propertyFactory.CreateProperty(ReqId, Value);
            logEvent.AddOrUpdateProperty(prop);
        }
    }
}
