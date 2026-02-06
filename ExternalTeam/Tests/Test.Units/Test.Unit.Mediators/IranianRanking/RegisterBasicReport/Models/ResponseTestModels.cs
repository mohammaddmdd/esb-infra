using Newtonsoft.Json;
using System.Collections.Generic;
using Test.Unit.Mediators.IranianRanking.RegisterBasicReport.Models.SubModels;

namespace Test.Unit.Mediators.IranianRanking.RegisterBasicReport.Models
{
    public class ResponseTest
    {
        [JsonProperty("data")]
        public DataResponseTest Data { get; set; }

        [JsonProperty("messageList")]
        public List<string> MessageList { get; set; }

        [JsonProperty("total")]
        public long? Total { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }
    }
}
