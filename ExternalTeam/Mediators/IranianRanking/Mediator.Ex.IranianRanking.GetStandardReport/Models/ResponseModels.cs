using Mediator.Ex.IranianRanking.GetStandardReport.Models.SubModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.GetStandardReport.Models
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
        public StandardInquiryViewModelResponse Data { get; set; }
    }
}
