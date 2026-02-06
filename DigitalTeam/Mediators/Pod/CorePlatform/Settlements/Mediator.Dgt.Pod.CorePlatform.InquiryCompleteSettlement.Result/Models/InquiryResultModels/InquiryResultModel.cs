using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models.InquiryResultModels
{
    public class InquiryResult
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public InquiryResultData ResultData { get; set; }
    }
}