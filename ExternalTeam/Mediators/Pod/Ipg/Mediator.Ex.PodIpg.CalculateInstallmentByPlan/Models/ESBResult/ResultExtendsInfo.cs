using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultExtendsInfo
    {
        public long? MaximumExtendingCount { get; set; }
        public long? MinimumExtendingDuration { get; set; }
        public long? MaximumExtendingDuration { get; set; }
        public long? MinimumDueDateIntervalDuration  { get; set; }
        public decimal? ExtendedCommissionRate { get; set; }
        public List<string> ExtendPayItem { get; set; }
        public string DepositAccountNumber { get; set; }
    }
}
