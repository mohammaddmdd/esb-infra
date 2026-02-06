using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models
{
    public class Response
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }

        [JsonProperty("content")]
        public EventResponse Content { get; set; }

        [JsonProperty("totalCount")]
        public long? TotalCount { get; set; }

        [JsonProperty("price")]
        public decimal? Price { get; set; }

        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("trackerId")]
        public string TrackerId { get; set; }
    }
}
