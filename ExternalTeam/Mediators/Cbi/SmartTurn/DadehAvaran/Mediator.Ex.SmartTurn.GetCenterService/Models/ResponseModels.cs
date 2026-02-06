using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.SmartTurn.GetCenterService.Models.SubModels;

namespace Mediator.Ex.SmartTurn.GetCenterService.Models
{
    public class Response
    {
        [JsonProperty("centerId")]
        public string CenterId { get; set; }

        [JsonProperty("data")]
        public List<Data> Data { get; set; }

        [JsonProperty("totalCount")]
        public string TotalCount { get; set; }

        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("errors")]
        public object Errors { get; set; }
    }
}
