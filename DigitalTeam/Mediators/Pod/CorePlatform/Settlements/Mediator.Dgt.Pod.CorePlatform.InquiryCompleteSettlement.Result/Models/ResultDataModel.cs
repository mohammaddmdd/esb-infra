using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models.InquiryResultModels;
using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models.ResultModels;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultSettlement Result { get; set; }

        public static ResultData Create(InquiryResultData data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                Count = data.Count,
                Ott = data.Ott,
                ReferenceNumber = data.ReferenceNumber,
                Result = data.Result?.FirstOrDefault()
            };
        }
    }
}