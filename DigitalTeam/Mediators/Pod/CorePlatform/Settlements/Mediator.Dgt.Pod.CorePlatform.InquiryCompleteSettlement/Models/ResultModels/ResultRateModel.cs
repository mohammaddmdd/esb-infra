using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
{
    public class ResultRate
    {
        public decimal? MyRate { get; set; }

        public decimal? RateRate { get; set; }

        public long? RateCount { get; set; }

        public static ResultRate Create(ResponseRate data)
        {
            if (data == null)
                return null;

            return new ResultRate()
            {
                MyRate = data.MyRate,
                RateCount = data.RateCount,
                RateRate = data.Rate
            };
        }
    }
}