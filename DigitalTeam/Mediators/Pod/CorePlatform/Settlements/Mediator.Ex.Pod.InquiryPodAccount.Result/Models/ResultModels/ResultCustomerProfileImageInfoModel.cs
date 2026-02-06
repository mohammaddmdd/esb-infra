using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultCustomerProfileImageInfo : ResultBaseImageInfo
    {
        public static ResultCustomerProfileImageInfo Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultCustomerProfileImageInfo() { };
        }
    }
}