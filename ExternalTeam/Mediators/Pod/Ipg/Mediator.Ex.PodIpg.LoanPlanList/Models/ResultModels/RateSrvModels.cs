using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models
{   
    public class RateSrvResult
    {
        public decimal? MyRate { get; set; }

        public decimal? Rate { get; set; }

        public long? RateCount { get; set; }

        public static RateSrvResult Set(RateSrv response)
        {
            if (response == null)
                return null;

            return new RateSrvResult
            {
                MyRate = response.MyRate,
                Rate = response.Rate,
                RateCount = response.RateCount
            };
        }
    }
}
