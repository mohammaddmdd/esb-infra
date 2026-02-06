

using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.IranianRanking.BlockedPerson.Models.SubModels;

namespace Mediator.Ex.IranianRanking.BlockedPerson.Models
{
    public class Response
    {
        //[JsonProperty("data")]
        //public DataResponse Data { get; set; }
        [JsonProperty("data")]
        public object Data { get; set; }

        [JsonProperty("messageList")]
        public List<string> MessageList { get; set; }

        [JsonProperty("total")]
        public long? Total { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }
    }
}
