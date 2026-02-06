using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models.ResultModels;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models.InquiryResultModels
{
    public class InquiryResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultSettlement> Result { get; set; }
    }
}