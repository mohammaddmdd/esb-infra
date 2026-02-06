using Serilog;
using Serilog.Configuration;

namespace IBMProxyHost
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
