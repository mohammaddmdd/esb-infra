using Mediator.Dgt.Pod.CorePlatform.InquiryPodNationalCode.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodNationalCode.Models.ResultModels
{
    public class ResultInquiryNationalCode
    {
        public string NationalCode { get; set; }
        public string RelationType { get; set; }

        public static ResultInquiryNationalCode Create(ResponseData response)
        {
            if (response == null)
                return null;

            return new ResultInquiryNationalCode()
            {
               NationalCode = response.NationalCode,
               RelationType = response.RelationType
            };


        }
    }
}
