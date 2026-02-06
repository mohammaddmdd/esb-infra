using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResultModels
{
    public class ResultRate
    {

        public long? MyRate { get; set; }

        public long? Rate { get; set; }

        public long? RateCount { get; set; }

        public static ResultRate Create(ResponseRate data)
        {
            if (data == null)
                return null;

            return new ResultRate()
            {
                Rate = data.Rate,
                MyRate = data.MyRate,
                RateCount = data.MyRate
            };
        }
    }
}
