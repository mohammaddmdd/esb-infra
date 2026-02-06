using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.SmartTurn.GetCenters.Models.SubModels;

namespace Mediator.Ex.SmartTurn.GetCenters.Models
{
    public class Response
    {
        [JsonProperty("data")]
        public List<CenterResponse> Data { get; set; }

        [JsonProperty("totalCount")]
        public long? TotalCount { get; set; }

        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("errors")]
        public Error Errors { get; set; }
    }
}