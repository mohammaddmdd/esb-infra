using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Models.ResponseModels
{
    public class ResponseItem
    {
        [JsonProperty("PhoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("Type")]
        public long? Type { get; set; }

        [JsonProperty("Status")]
        public string Status { get; set; }

        [JsonProperty("IssueNumber")]
        public long? IssueNumber { get; set; }

        [JsonProperty("Created Date")]
        public string CreatedDate { get; set; }

        [JsonProperty("Updated Date")]
        public string UpdatedDate { get; set; }
    }
}