using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models
{
    public class Response
    {
        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }

        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("price")]
        public double? Price { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("totalCount")]
        public long? TotalCount { get; set; }

        [JsonProperty("trackerId")]
        public string TrackerId { get; set; }
    }
}
