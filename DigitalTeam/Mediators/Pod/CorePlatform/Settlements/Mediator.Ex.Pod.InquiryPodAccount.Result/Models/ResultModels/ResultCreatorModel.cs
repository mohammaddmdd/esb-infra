using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultCreator : ResultBaseUser
    {
        public static ResultCreator Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultCreator() { };
        }
    }
}