using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.PodInquiryResult.Models.InquiryPodBusinessInfoResponseModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.PodInquiryResult.Models.InquiryPodBusinessInfoResultModels
{
    public class ResultBusinessInfo
    {
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("RsCode")]
        public int RsCode { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("ErrorList")]
        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty("ResultData")]
        public ResultBusinessInfoResultData ResultData { get; set; }
    }
}
