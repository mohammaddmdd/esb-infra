using Newtonsoft.Json;
using Mediator.Ex.SmartTurn.GetToken.Models.SubModels;

namespace Mediator.Ex.SmartTurn.GetToken.Models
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
        public object Errors { get; set; }
    }      
}
