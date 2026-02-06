using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultGrantorSupplyAccount
    {
        public string Level { get; set; }

        public string LevelName { get; set; }

        public long? Value { get; set; }

        public static ResultGrantorSupplyAccount Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultGrantorSupplyAccount() { };
        }
    }
}