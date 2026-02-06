using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.ProfileEventsActivation.Models
{
    public class ResponseTest
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("content")]
        public bool? Content { get; set; }

        [JsonProperty("totalCount")]
        public long? TotalCount { get; set; }

        [JsonProperty("price")]
        public decimal? Price { get; set; }

        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("referenceId")]
        public string ReferenceId { get; set; }

        [JsonProperty("trackerId")]
        public string TrackerId { get; set; }
    }
}
