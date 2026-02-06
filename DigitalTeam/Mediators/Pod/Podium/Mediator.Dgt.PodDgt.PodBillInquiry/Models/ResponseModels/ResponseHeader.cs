using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResponseModels
{
    public class ResponseHeader
    {
        [JsonProperty("Keep-Alive")]
        public string KeepAlive { get; set; }

        [JsonProperty("AR-PoweredBy")]
        public string ArPoweredBy { get; set; }

        [JsonProperty("AR-ATIME")]
        public string ArAtime { get; set; }

        [JsonProperty("Server")]
        public string Server { get; set; }

        [JsonProperty("Connection")]
        public string Connection { get; set; }

        [JsonProperty("Upgrade")]
        public string Upgrade { get; set; }

        [JsonProperty("Date")]
        public string Date { get; set; }

        [JsonProperty("Accept-Ranges")]
        public string AcceptRanges { get; set; }

        [JsonProperty("AR-Request-ID")]
        public string ArRequestId { get; set; }

        [JsonProperty("Cache-Control")]
        public string CacheControl { get; set; }

        [JsonProperty("AR-SID")]
        public long ArSid { get; set; }

        [JsonProperty("Vary")]
        public string Vary { get; set; }

        [JsonProperty("Expires")]
        public string Expires { get; set; }

        [JsonProperty("X-XSS-Protection")]
        public string XXssProtection { get; set; }

        [JsonProperty("Content-Type")]
        public string ContentType { get; set; }
    }
}
