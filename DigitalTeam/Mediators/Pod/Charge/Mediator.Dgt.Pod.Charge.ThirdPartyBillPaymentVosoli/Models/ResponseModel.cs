using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Charge.ThirdPartyBillPaymentVosoli.Models
{
    public class Response
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("totalCount")]
        public long? TotalCount { get; set; }

        [JsonProperty("lastUpdated")]
        public long? LastUpdated { get; set; }

        [JsonProperty("trackerId")]
        public string TrackerId { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("referenceId")]
        public string ReferenceId { get; set; }


        [JsonProperty("content")]
        public object Content { get; set; }
    }
}
