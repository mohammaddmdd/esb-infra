using System;
using System.Collections.Generic;
using System.Net.Http;

namespace ProxyApi.Models
{
    [Serializable]
    public class HttpRequestModel
    {
        public byte[] Content { get; set; }
        public Dictionary<string, string> RequestHeaders { get; set; }
        public string Url { get; set; }
        public HttpMethod MethodType { get; set; }
        public string ContentType { get; set; }
        public string AcceptType { get; set; }
        public string ContentEncoding { get; set; }
        public int TimeOut { get; set; }
        public int Retry { get; set; }
    }
}