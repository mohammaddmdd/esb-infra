using System.Collections.Generic;
using Mediator.Ex.PodIpg.LoanPlanList.Extentions;
using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels
{
    public class LoanContractExtendInfoSrvResult
    {
        public long? MaximumExtendingCount { get; set; }

        public long? MinimumExtendingDuration { get; set; }

        public long? MaximumExtendingDuration { get; set; }

        public long? MinimumDueDateIntervalDuration { get; set; }

        public decimal? ExtendedCommissionRate { get; set; }

        public List<string> ExtendPayItem { get; set; }

        public string DepositAccountNumber { get; set; }

        public static LoanContractExtendInfoSrvResult Set(LoanContractExtendInfoSrv response)
        {
            if (response == null)
                return null;

            return new LoanContractExtendInfoSrvResult
            {
                MaximumExtendingCount = response.MaximumExtendingCount,
                MinimumExtendingDuration = response.MinimumExtendingDuration,
                MaximumExtendingDuration = response.MaximumExtendingDuration,
                MinimumDueDateIntervalDuration = response.MinimumDueDateIntervalDuration,
                ExtendedCommissionRate = response.ExtendedCommissionRate,
                ExtendPayItem = response.ExtendPayItem,
                DepositAccountNumber = response.DepositAccountNumber
            };
        }
    }
}
