using Newtonsoft.Json;

namespace Mediator.Ex.SmartTurn.ConfirmBooking.Models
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
    }
}
