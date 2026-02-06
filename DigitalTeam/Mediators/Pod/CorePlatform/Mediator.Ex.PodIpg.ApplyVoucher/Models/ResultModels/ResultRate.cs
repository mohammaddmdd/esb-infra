using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultRate
    {
        public decimal? MyRate { get; set; }

        public decimal? Rate { get; set; }

        public long? RateCount { get; set; }

        internal static ResultRate Create(ResponseRate data)
        {
            if (data == null)
                return null;
            return new ResultRate()
            {
                RateCount = data.RateCount,
                Rate = data.Rate,
                MyRate = data.MyRate,
            };
        }
    }
}
