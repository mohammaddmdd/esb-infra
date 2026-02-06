using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpReports.Models.ResponseModels
{
    public class ResponseOtpReportsData
    {
        [JsonProperty("items")]
        public List<ResponseItem> Items { get; set; }

        [JsonProperty("additional")]
        public ResponseAdditional Additional { get; set; }

        [JsonProperty("issueNumber")]
        public long? IssueNumber { get; set; }
    }
}