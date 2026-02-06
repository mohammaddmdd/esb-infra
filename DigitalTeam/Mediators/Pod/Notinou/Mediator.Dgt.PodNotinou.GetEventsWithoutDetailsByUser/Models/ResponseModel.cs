using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models.ResponseModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models
{
    internal class Response
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("content")]
        public List<ResponseContent> Content { get; set; }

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

        [JsonProperty("referenceId")]
        public string ReferenceId { get; set; }
    }
}