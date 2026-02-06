using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultOwner : ResultBaseUser
    {
        public static ResultOwner Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultOwner() { };
        }
    }
}