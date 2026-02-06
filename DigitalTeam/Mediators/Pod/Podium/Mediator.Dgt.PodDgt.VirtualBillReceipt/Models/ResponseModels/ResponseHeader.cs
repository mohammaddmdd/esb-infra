using Newtonsoft.Json;
namespace Mediator.Dgt.PodDgt.VirtualBillReceipt.Models.ResponseModels
{
    public class ResponseHeader
    {
        [JsonProperty("Transfer-Encoding")]
        public string TransferEncoding { get; set; }

        [JsonProperty("X-Cache")]
        public string XCache { get; set; }

        [JsonProperty("Server")]
        public string Server { get; set; }

        [JsonProperty("X-Cache-Lookup")]
        public string XCacheLookup { get; set; }

        [JsonProperty("Connection")]
        public string Connection { get; set; }

        [JsonProperty("Date")]
        public string Date { get; set; }

        [JsonProperty("Content-Type")]
        public string ContentType { get; set; }

        [JsonProperty("Via")]
        public string Via { get; set; }

    }
}
