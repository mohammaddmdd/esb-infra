using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;
using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultSettlement Result { get; set; }

        public static ResultData Create(ResultDataInquiry data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = data.ReferenceNumber,
                Count = data.Count,
                Ott = data.Ott,
                Result = null
            };
        }
    }
}