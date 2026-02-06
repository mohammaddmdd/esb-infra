using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.IranianRanking.GetAdvanceReport.Models.SubModels;
using Newtonsoft.Json.Linq;

namespace Mediator.Ex.IranianRanking.GetAdvanceReport.Models
{
    public class Response
    {
        [JsonProperty("data")]
        public AdvanceInquiryViewModelResponse Data { get; set; }        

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
