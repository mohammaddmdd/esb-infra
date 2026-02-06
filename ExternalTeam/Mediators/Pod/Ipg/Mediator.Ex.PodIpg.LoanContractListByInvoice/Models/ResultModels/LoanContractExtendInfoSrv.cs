using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResultModels
{
    public class LoanContractExtendInfoSrv
    {
        public long? MaximumExtendingCount { get; set; }
        public long? MinimumExtendingDuration { get; set; }
        public long? MaximumExtendingDuration { get; set; }
        public long? MinimumDueDateIntervalDuration { get; set; }
        public decimal? ExtendedCommissionRate { get; set; }
        public List<string> ExtendPayItem { get; set; }
        public string DepositAccountNumber { get; set; }

        public static LoanContractExtendInfoSrv Set(ResponseResultModels.LoanContractExtendInfoSrv loanContract)
        {
            if (loanContract == null)
                return null;

            return new LoanContractExtendInfoSrv()
            {
                DepositAccountNumber = loanContract.DepositAccountNumber,
                ExtendedCommissionRate = loanContract.ExtendedCommissionRate,
                ExtendPayItem = loanContract.ExtendPayItem,
                MaximumExtendingCount = loanContract.MaximumExtendingCount,
                MaximumExtendingDuration = loanContract.MaximumExtendingDuration,
                MinimumDueDateIntervalDuration = loanContract.MinimumDueDateIntervalDuration,
                MinimumExtendingDuration = loanContract.MinimumExtendingDuration
            };
        }
    }
}