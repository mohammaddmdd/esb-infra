using Mediator.Dgt.PodNotinou.InvokeEvent.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.InvokeEvent.Models
{
    public class Response
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }

        [JsonProperty("content")]
        public Content Content { get; set; }

        [JsonProperty("totalCount")]
        public int? TotalCount { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("price")]
        public decimal? Price { get; set; }

        [JsonProperty("referenceId")]
        public string ReferenceId { get; set; }

        [JsonProperty("trackerId")]
        public string TrackerId { get; set; }
    }
}