using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetInvoiceSettings.Models.ResponseModels
{
    public class ResponseIssueAutomatic
    {
        [JsonProperty("currentJobFromDate")]
        public string CurrentJobFromDate { get; set; }

        [JsonProperty("currentJobToDate")]
        public string CurrentJobToDate { get; set; }

        [JsonProperty("cycleNumber")]
        public string CycleNumber { get; set; }

        [JsonProperty("fromBeginningYear")]
        public bool? FromBeginningYear { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("nextIssueDateTimeStamp")]
        public long? NextIssueDateTimeStamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("variables")]
        public ResponseVariable Variables { get; set; }
    }
}
