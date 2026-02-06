using Mediator.Ex.IranianRanking.AccountLogin.Models.SubModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.AccountLogin.Models
{
    public class Response
    {
        [JsonProperty("data")]
        public ResponseData Data { get; set; }

        [JsonProperty("messageList")]
        public List<string> MessageList { get; set; }

        [JsonProperty("total")]
        public long? Total { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }
    }
}
