
using Mediator.Ex.SmartTurn.AddBooking.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.SmartTurn.AddBooking.Models
{
    public class Response
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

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
