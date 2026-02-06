using Newtonsoft.Json;
using System.Net;

namespace SmsNotifStatusContradiction.Models
{
    public class EsbCacheItem
    {
        public string Response { get; set; }
        public Dictionary<string, string[]> Headers { get; set; }
        public string Content_Type { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public DateTime CacheDateTime { get; set; }

        public static EsbCacheItem Create(Response response, DateTime cacheDateTime, HttpStatusCode httpStatusCode, string contentType)
        {
            return new EsbCacheItem
            {
                Response = JsonConvert.SerializeObject(response),
                CacheDateTime = cacheDateTime,
                StatusCode = httpStatusCode,
                Content_Type = contentType,

            };
        }
    }
}
