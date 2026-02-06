using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels
{   
    public class LoanGrantorSrvResult
    {
        public long? Id { get; set; }

        public BusinessSoftSrvResult Business { get; set; }

        public string SupplyAmountTypeCode { get; set; }

        public string SupplyAmountValue { get; set; }

        public bool? Enable { get; set; }

        public GuildSrvResult Guild { get; set; }

        public GuildSrvResult InterestGuild { get; set; }

        public GuildSrvResult PenaltyGuild { get; set; }

        public static LoanGrantorSrvResult Set(LoanGrantorSrv response)
        {
            if (response == null)
                return null;

            return new LoanGrantorSrvResult
            {
                Id = response.Id,
                Business = BusinessSoftSrvResult.Set(response.Business),
                SupplyAmountTypeCode = response.SupplyAmountTypeCode,
                SupplyAmountValue = response.SupplyAmountValue,
                Enable = response.Enable,
                Guild = GuildSrvResult.Set(response.Guild),
                InterestGuild = GuildSrvResult.Set(response.InterestGuild),
                PenaltyGuild = GuildSrvResult.Set(response.PenaltyGuild)
            };
        }
    }
}
