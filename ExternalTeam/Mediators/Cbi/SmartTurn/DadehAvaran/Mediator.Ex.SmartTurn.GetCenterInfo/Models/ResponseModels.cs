using Newtonsoft.Json;
using Mediator.Ex.SmartTurn.GetCenterInfo.Models.SubModels;

namespace Mediator.Ex.SmartTurn.GetCenterInfo.Models
{
    public class Response
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("errors")]
        public Error Errors { get; set; }
    }
}
