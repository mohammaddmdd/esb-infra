using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using System.Collections.Generic;
using System.Net;

namespace Mediator.Proxy.QueueCallEsb.Result.Models
{
    public class InputRequest
    {
        public HttpStatusCode StatusCode { get; set; }
        public string ContentType { get; set; }
        public string Body { get; set; }
        public List<Header> Headers { get; set; }
    }
}
