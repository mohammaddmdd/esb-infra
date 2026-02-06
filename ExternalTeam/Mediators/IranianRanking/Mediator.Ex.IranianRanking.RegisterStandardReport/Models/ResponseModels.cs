using Mediator.Ex.IranianRanking.RegisterStandardReport.Models.SubModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.RegisterStandardReport.Models
{
    public class Response
    {
        [JsonProperty("data")]
        public DataResponse Data { get; set; }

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
