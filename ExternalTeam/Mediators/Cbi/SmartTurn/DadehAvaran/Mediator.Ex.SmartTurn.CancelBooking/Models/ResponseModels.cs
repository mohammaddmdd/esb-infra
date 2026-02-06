using Newtonsoft.Json;

namespace Mediator.Ex.SmartTurn.CancelBooking.Models
{
    public class Response
    {        
        [JsonProperty("data")]
        public object Data { get; set; }
      
        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("errors")]
        public object Errors { get; set; }
    }
}
