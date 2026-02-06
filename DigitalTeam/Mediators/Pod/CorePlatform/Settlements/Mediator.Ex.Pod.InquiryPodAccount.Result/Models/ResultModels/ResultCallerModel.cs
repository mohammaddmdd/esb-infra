using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultCaller : ResultBaseUser
    {
        public static ResultCaller Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultCaller() { };
        }
    }
}