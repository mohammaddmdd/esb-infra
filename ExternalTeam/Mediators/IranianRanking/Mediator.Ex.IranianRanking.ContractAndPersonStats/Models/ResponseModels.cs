using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.IranianRanking.ContractAndPersonStats.Models.SubModels;

namespace Mediator.Ex.IranianRanking.ContractAndPersonStats.Models
{
    public class Response
    {
        [JsonProperty("data")]
        public ContractAndPersonStatsInquiryViewModel Data { get; set; }

        [JsonProperty("messageList")]
        public List<string> MessageList { get; set; }

        [JsonProperty("total")]
        public long? Total { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }
    }
}
