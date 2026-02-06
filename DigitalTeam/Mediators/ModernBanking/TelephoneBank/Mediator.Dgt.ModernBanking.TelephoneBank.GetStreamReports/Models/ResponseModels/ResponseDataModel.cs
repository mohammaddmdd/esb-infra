using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Models.ResponseModels
{
    public class ResponseData
    {
        [JsonProperty("items")]
        public List<ResponseItem> Items { get; set; }

        [JsonProperty("additional")]
        public ResponseAdditional Additional { get; set; }

        [JsonProperty("issueNumber")]
        public long? IssueNumber { get; set; }
    }
}