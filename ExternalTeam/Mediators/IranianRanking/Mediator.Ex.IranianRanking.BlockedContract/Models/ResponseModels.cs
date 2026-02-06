using Mediator.Ex.IranianRanking.BlockedContract.Models.SubModels;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mediator.Ex.IranianRanking.BlockedContract.Models
{
    public class Response
    {
        [JsonProperty("messageList")]
        public List<string> MessageList { get; set; }

        [JsonProperty("message")]
        public Dictionary<string, string> Message { get; set; }

        [JsonProperty("total")]
        public long? Total { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        //[JsonProperty("data")]
        //public DataResponse Data { get; set; }
        public object Data { get; set; }
    }
}
