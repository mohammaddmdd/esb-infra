using Mediator.Dgt.Pod.CorePlatform.InquiryPodNationalCode.Models.ResultModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodNationalCode.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultInquiryNationalCode> Result { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = response.Result?.Select(ResultInquiryNationalCode.Create).ToList()
            };

        }
    }
}
