using Mediator.Dgt.ModernBanking.VBank.InquiryBlockedDepositBroker.Models.ResponseModels;
using Mediator.Dgt.ModernBanking.VBank.InquiryBlockedDepositBroker.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryBlockedDepositBroker.Models
{
    internal class ResultData
    {
        public List<ResultBlockedDepositBroker> BlockedDepositBroker { get; set; }

        public static ResultData Create(List<ResponseBlockedDepositBroker> blockedDepositBroker)
        {
            if (!(blockedDepositBroker?.Any()).GetValueOrDefault(false))
                return null;

            return new ResultData()
            {
                BlockedDepositBroker = blockedDepositBroker?.Select(ResultBlockedDepositBroker.Create).ToList()
            };
        }
    }
}