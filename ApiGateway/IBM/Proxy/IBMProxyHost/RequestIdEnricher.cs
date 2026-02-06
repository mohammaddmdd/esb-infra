using Serilog.Core;
using Serilog.Events;

namespace IBMProxyHost
{
	public class RequestIdEnricher : ILogEventEnricher
	{
		private readonly IHttpContextAccessor _contextAccessor;

		public RequestIdEnricher(IHttpContextAccessor context)
		{
			_contextAccessor = context;
		}

		public void Enrich(LogEvent logEvent, Serilog.Core.ILogEventPropertyFactory propertyFactory)
		{
			var requestId = RequestIdentifier.GetRequestId(_contextAccessor);

			var requestIdLogInfo = propertyFactory.CreateProperty("RequestId", requestId);
			logEvent.AddPropertyIfAbsent(requestIdLogInfo);
		}
	}
}
