using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Configuration;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;

namespace ServiceBus.ApiGateway.Infra.Log
{
    public static class LoggerEnrichmentExtensions
    {
        public static LoggerConfiguration WithClientId(
            this LoggerEnrichmentConfiguration enrich, IHttpContextAccessor callContextHttpContextAccessor)
        {
            if (enrich == null)
                throw new ArgumentNullException(nameof(enrich));

            ClientIdEnricher clientIdEnricher = new ClientIdEnricher(callContextHttpContextAccessor);
            return enrich.With(clientIdEnricher);
        }

        public static LoggerConfiguration WithRequestId(this LoggerEnrichmentConfiguration enrich)
        {
            if (enrich == null)
                throw new ArgumentNullException(nameof(enrich));

            RequestIdEnricher requestIdEnricher = new RequestIdEnricher();
            return enrich.With(requestIdEnricher);
        }
        public static LoggerConfiguration WithRemoveExtraProperty(this LoggerEnrichmentConfiguration enrich)
        {
            if (enrich == null)
                throw new ArgumentNullException(nameof(enrich));

            ExtraPropertyRemoverEnricher extraPropertyRemover = new ExtraPropertyRemoverEnricher();
            return enrich.With(extraPropertyRemover);

        }
    }
}
