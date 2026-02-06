using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Proxy.QueueCallEsb.Models
{
    public class OutputRequest
    {
        public object Body { get; set; }
        public string Route { get; set; }
        public string Method { get; set; }
        public Dictionary<string, string> Headers { get; set; }

        public static OutputRequest Set(DispatcherMessage dispatcherMessage, string route, Dictionary<string, string> requestHeaders, byte[] bodyBytes)
        {
            return new OutputRequest()
            {
                Body = bodyBytes.ConvertToString().JsonDeserialize<object>(),
                Method = dispatcherMessage.HttpMethod.ToString(),
                Route = route,
                Headers = requestHeaders
            };
        }
    }
}
