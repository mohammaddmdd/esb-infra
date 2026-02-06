using Mediator.Ex.IranianRanking.GetBasicReport.Models.SubModels;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetBasicReport.Models
{
    public class Response
    {
        [JsonProperty("messageList")]
        public List<string> MessageList { get; set; }

        [JsonProperty("message")]
        public Dictionary<string, string> Message { get; set; }

        [JsonProperty("total")]
        public int? Total { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("data")]
        public BaseInquiryResponse Data { get; set; }
    }
}
