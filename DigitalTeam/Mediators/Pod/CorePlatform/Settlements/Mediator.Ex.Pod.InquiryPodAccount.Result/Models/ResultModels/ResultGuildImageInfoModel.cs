using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultGuildImageInfo : ResultBaseImageInfo
    {
        public static ResultGuildImageInfo Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultGuildImageInfo() { };
        }
    }
}