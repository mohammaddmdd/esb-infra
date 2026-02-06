using Mediator.Ex.SmartTurn.GetCalendar.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.SmartTurn.GetCalendar.Models
{
    public class Response
    {
        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("errors")]
        public object Errors { get; set; }

        [JsonProperty("totalCount")]
        public long? TotalCount { get; set; }

        [JsonProperty("data")]
        public List<DataResponse> Data { get; set; }
    }
}
