using Newtonsoft.Json;

namespace Mediator.Ex.TaxInvoice.InquiryByReferenceId.Models
{
    public class Response
    {
        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("uid")]
        public string Uid { get; set; }

        [JsonProperty("fiscalId")]
        public string FiscalId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("data")]
        public object Data { get; set; }

        [JsonProperty("packetType")]
        public string PacketType { get; set; }
    }
    public class FailedResponse
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
