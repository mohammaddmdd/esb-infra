using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.IranianRanking.GetInquiryStatsReport.Models.SubModels;
using Newtonsoft.Json.Linq;

namespace Mediator.Ex.IranianRanking.GetInquiryStatsReport.Models
{
    public class Response
    {
        [JsonProperty("data")]
        public InquiryStatsViewModel Data { get; set; }

        [JsonProperty("message")]
        public Dictionary<string, string> Message { get; set; }

        [JsonProperty("messageList")]
        public List<string> MessageList { get; set; }

        [JsonProperty("total")]
        public long? Total { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }
    }
}
