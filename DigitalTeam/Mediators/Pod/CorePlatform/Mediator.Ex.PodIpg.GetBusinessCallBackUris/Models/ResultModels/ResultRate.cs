using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResponseModels;

namespace Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResultModels
{
    public class ResultRate
    {
        public long? Rate { get; set; }

        public long? RateCount { get; set; }

        public long? MyRate { get; set; }

        internal static ResultRate Create(ResponseRate data)
        {
            if (data == null)
                return null;

            return new ResultRate()
            {
                Rate = data.Rate,
                MyRate = data.MyRate,
                RateCount = data.RateCount
            };
        }
    }
}
