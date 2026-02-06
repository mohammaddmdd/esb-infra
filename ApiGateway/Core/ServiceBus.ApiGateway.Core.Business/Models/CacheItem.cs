using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class EsbCacheItem
    {
        public string Response { get; set; }
        public Dictionary<string, string[]> Headers { get; set; }
        public string Content_Type { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public DateTime CacheDateTime { get; set; }
    }
}
