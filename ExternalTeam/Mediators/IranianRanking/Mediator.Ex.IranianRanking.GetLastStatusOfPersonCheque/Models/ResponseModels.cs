using Mediator.Ex.IranianRanking.GetLastStatusOfPersonCheque.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetLastStatusOfPersonCheque.Models
{
    public class Response
    {
        [JsonProperty("data")]
        public ResponseData Data { get; set; }

        [JsonProperty("messageList")]
        public List<string> MessageList { get; set; }

        [JsonProperty("message")]
        public MessageResponse Message { get; set; }

        [JsonProperty("total")]
        public long? Total { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }
    }
    public class MessageResponse
    {
        [JsonProperty("Message")]
        public List<string> Message { get; set; }
    }
}
