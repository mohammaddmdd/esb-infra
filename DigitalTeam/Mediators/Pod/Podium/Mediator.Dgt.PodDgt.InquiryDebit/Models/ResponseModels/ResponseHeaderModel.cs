using Newtonsoft.Json;
namespace Mediator.Dgt.PodDgt.InquiryDebit.Models.ResponseModels
{
    public class ResponseHeader
    {
        [JsonProperty("Transfer-Encoding")]
        public string TransferEncoding { get; set; }

        [JsonProperty("X-Cache")]
        public string XCache { get; set; }

        [JsonProperty("Server")]
        public string Server { get; set; }

        [JsonProperty("Access-Control-Allow-Methods")]
        public string AccessControlAllowMethods { get; set; }

        [JsonProperty("Connection")]
        public string Connection { get; set; }

        [JsonProperty("Date")]
        public string Date { get; set; }

        [JsonProperty("Access-Control-Allow-Headers")]
        public string AccessControlAllowHeaders { get; set; }

        [JsonProperty("Via")]
        public string Via { get; set; }

        [JsonProperty("Access-Control-Expose-Headers")]
        public string AccessControlExposeHeaders { get; set; }

        [JsonProperty("X-Cache-Lookup")]
        public string XCacheLookup { get; set; }

        [JsonProperty("Vary")]
        public string Vary { get; set; }

        [JsonProperty("X-XSS-Protection")]
        public string XXSSProtection { get; set; }

        [JsonProperty("Content-Type")]
        public string ContentType { get; set; }
    }
}