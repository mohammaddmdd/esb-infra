using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResponseModels
{
    public class ResponseHeader
    {
        [JsonProperty("Keep-Alive")]
        public string KeepAlive { get; set; }

        [JsonProperty("AR-PoweredBy")]
        public string ARPoweredBy { get; set; }

        [JsonProperty("AR-ATIME")]
        public string ARATIME { get; set; }

        public string Server { get; set; }

        public string Connection { get; set; }

        public string Upgrade { get; set; }

        public string Date { get; set; }

        [JsonProperty("pragma")]
        public string Pragma { get; set; }

        [JsonProperty("Accept-Ranges")]
        public string AcceptRanges { get; set; }

        [JsonProperty("AR-Request-ID")]
        public string ARRequestID { get; set; }

        [JsonProperty("Cache-Control")]
        public string CacheControl { get; set; }

        [JsonProperty("AR-SID")]
        public string ARSID { get; set; }

        public string Vary { get; set; }

        public string Expires { get; set; }

        [JsonProperty("X-XSS-Protection")]
        public string XXSSProtection { get; set; }

        [JsonProperty("Content-Type")]
        public string ContentType { get; set; }
    }

}
