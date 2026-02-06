using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class HttpRequestModel
    {
        public byte[] Content { get; set; }
        public List<KeyValuePair<string, string>> PostData { get; set; }
        public Dictionary<string, string[]> RequestHeaders { get; set; }
        public List<NameValueHeaderValue> ContentHeaders { get; set; }
        public List<NameValueHeaderValue> ContentTypeParameters { get; set; }
        public List<NameValueHeaderValue> Parameters { get; }
        public string Url { get; set; }
        public HttpMethod MethodType { get; set; }
        public string ContentType { get; set; }
        public List<StringWithQualityHeaderValue> AcceptEncoding { get; set; }
        public List<string> ContentEncoding { get; set; }
        public IDictionary<string, object> Properties { get; set; }
        public int TimeOut { get; set; }
        public int Retry { get; set; }
       
        public HttpRequestModel()
        {            
            RequestHeaders = new Dictionary<string, string[]>();
            Parameters = new List<NameValueHeaderValue>();
            AcceptEncoding = new List<StringWithQualityHeaderValue>();
            ContentEncoding = new List<string>();
            Properties = new Dictionary<string, object>();
        }
    }
}
