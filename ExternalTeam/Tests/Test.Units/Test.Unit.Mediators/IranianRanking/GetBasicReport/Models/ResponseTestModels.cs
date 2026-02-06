using Test.Unit.Mediators.IranianRanking.GetBasicReport.Models.SubModels;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Test.Unit.Mediators.IranianRanking.GetBasicReport.Models
{
    public class ResponseTest
    {
        [JsonProperty("messageList")]
        public List<string> MessageList { get; set; }

        [JsonProperty("total")]
        public int? Total { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }
        [JsonProperty("data")]
        public BaseInquiryResponseTest Data { get; set; }
    }
}
