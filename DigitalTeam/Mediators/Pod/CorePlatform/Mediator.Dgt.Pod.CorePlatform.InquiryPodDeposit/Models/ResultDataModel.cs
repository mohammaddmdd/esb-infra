using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models.ResultDataModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultInquiryPodDeposit Result { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;
            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = ResultInquiryPodDeposit.Create(response.Result)
            };
        }
    }
}
