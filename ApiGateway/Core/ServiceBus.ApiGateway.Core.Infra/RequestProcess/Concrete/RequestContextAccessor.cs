using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction;
using System.Threading;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete
{
    public class RequestContextAccessor : IRequestContextAccessor
    {

        private static AsyncLocal<(string traceIdentifier, RequestContext context)> _requestContextCurrent = new AsyncLocal<(string traceIdentifier, RequestContext context)>();
        public RequestContext RequestContext
        {
            get
            {
                var value = _requestContextCurrent.Value;
                return value.traceIdentifier == value.context?.TraceIdentifier ? value.context : null;
            }
            set
            {
                _requestContextCurrent.Value = (value?.TraceIdentifier, value);
            }

        }
    }
}
