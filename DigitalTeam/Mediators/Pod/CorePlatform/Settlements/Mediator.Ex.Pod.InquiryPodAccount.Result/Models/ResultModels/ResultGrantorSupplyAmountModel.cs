using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultGrantorSupplyAmount
    {
        public string Level { get; set; }

        public string LevelName { get; set; }

        public long? Value { get; set; }

        public static ResultGrantorSupplyAmount Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultGrantorSupplyAmount() { };
        }
    }
}