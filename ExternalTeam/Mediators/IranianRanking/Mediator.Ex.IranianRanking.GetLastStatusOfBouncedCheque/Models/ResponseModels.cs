using Newtonsoft.Json;
using Mediator.Ex.IranianRanking.GetLastStatusOfBouncedCheque.Models.SubModels;

namespace Mediator.Ex.IranianRanking.GetLastStatusOfBouncedCheque.Models
{
    public class Response
    {
        [JsonProperty("data")]
        public List<DataInput> Data { get; set; }

        [JsonProperty("messageList")]
        public List<string> MessageList { get; set; }

        [JsonProperty("message")]
        public Dictionary<string, string> Message { get; set; }

        [JsonProperty("total")]
        public long? Total { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }
    }
}
