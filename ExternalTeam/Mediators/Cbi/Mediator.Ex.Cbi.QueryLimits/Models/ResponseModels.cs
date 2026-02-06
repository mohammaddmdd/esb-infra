using Newtonsoft.Json;
using Mediator.Ex.Cbi.QueryLimits.Models.SubModels;

namespace Mediator.Ex.Cbi.QueryLimits.Models
{
    public class SuccessResponse
    {
        [JsonProperty("trackingCode")]
        public string TrackingCode { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("result")]
        public bool? Result { get; set; }
    }

    public class FailedResponse
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("traceId")]
        public string TraceId { get; set; }

        [JsonProperty("errors")]
        public object Errors { get; set; }
    }
}
