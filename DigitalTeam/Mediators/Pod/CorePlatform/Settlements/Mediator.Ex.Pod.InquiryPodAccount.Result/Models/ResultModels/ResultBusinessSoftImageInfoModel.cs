using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultBusinessSoftImageInfo : ResultBaseImageInfo
    {
        public static ResultBusinessSoftImageInfo Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultBusinessSoftImageInfo() { };
        }
    }
}