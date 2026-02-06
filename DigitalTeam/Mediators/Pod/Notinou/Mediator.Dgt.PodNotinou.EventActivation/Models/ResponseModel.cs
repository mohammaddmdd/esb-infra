using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.EventActivation.Models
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
        public bool? Content { get; set; }

        [JsonProperty("totalCount")]
        public long? TotalCount { get; set; }

        [JsonProperty("price")]
        public decimal? Price { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }
    }
}
