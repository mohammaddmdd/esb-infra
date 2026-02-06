using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Configuration;
using Simulator.Shared.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Extensions
{
    public static class LoggerEnrichmentExtensions
    {
        public static LoggerConfiguration WithRequestId(this LoggerEnrichmentConfiguration enrich, IHttpContextAccessor contextAccessor)
        {
            if (enrich == null)
                throw new ArgumentNullException(nameof(enrich));

            RequestIdEnricher requestIdEnricher = new RequestIdEnricher(contextAccessor);
            return enrich.With(requestIdEnricher);
        }
    }
}
