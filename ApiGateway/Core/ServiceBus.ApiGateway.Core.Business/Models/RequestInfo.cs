using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class RequestInfo
    {
        public HttpMethodType HttpMethod { get; set; }
        public string ContentType { get; set; }
        public string AcceptEncoding { get; set; }
        public string ContentEncoding { get; set; }
        public string ApiKey { get; set; }
        public string ClientIP { get; set; }
        public byte[] BodyBytes { get; set; }
        public Dictionary<string, string[]> Headers { get; set; }
        public Uri Uri { get; set; }
        public int? ServerPort { get; set; }
        public bool IsAsync { get; set; }
        public string RequestId { get; set; }
    }
}
