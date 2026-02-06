using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.PodInquiryResult.Models.InquiryPodBusinessInfoResponseModels
{
    public class ResultBusinessInfoResultData
    {
        [JsonProperty("ReferenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("Count")]
        public int? Count { get; set; }

        [JsonProperty("Ott")]
        public string Ott { get; set; }

        [JsonProperty("Result")]
        public ResultBusinessInfoResultDetails Result { get; set; }
    }
}
