
using System.Collections.Generic;
using System.Net;

namespace ServiceBus.ApiGateway.Core.Infra.MessageQueue
{
    public interface IResponseMessage
    {
        public string RequestId { get; set; }
        public string Content { get; set; }
        public int HttpStatusCode { get; set; }
        public string ContentType { get; set; }
        public string RequestUrl { get; set; }
        public Dictionary<string, string[]> Headers { get; set; }
        public List<Cookie> Cookies { get; set; }
        public bool IsSuccessStatusCode { get; set; }
        public long EsbResponseTime { get; set; }
        public long ProxyResponseTime { get; set; }
        public string ContentEncoding { get; set; }


    }
}
