using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultRate
    {
        public decimal? MyRate { get; set; }

        public decimal? RateRate { get; set; }

        public long? RateCount { get; set; }

        public static ResultRate Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultRate() { };
        }
    }
}