using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.PodInquiryResult.Models.InquiryPodBusinessInfoResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.PodInquiryResult.Models
{
    public class ResultData
    {

        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public string Result { get; set; }//Object

        public static ResultData Create(ResultBusinessInfoResultData data)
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
