using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultRelatedUser : ResultBaseUser
    {
        public static ResultRelatedUser Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultRelatedUser() { };
        }
    }
}