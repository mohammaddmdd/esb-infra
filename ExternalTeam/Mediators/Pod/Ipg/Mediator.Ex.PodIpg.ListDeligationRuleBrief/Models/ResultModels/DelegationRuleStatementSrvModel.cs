using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResultModels
{
    public class DelegationRuleStatementSrvResult
    {
        public long? Id { get; set; }

        public string UsePeriod { get; set; }

        public long? UsePeriodCount { get; set; }

        public long? MaxTryCount { get; set; }

        public static DelegationRuleStatementSrvResult Set(DelegationRuleStatementSrv response)
        {
            if (response == null)
                return null;

            return new DelegationRuleStatementSrvResult
            {
                Id = response.Id,
                UsePeriod = response.UsePeriod,
                UsePeriodCount = response.UsePeriodCount,
                MaxTryCount = response.MaxTryCount
            };
        }
    }
}
