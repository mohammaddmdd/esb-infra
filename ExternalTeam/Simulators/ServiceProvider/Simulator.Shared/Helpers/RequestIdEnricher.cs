using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Helpers
{
    public class RequestIdEnricher : ILogEventEnricher
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public RequestIdEnricher(IHttpContextAccessor context)
        {
            _contextAccessor = context;
        }

        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            string requestId;

            requestId = SimulatedRequestIdentifier.GetRequestId(_contextAccessor);

            var requestIdLogInfo = propertyFactory.CreateProperty("RequestId", requestId);
            logEvent.AddOrUpdateProperty(requestIdLogInfo);
        }
    }
}
