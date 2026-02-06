using Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Models.ResponseModels;
using Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Models
{
    internal class ResultData
    {
        public List<ResultActivityDepositBroker> ActivityDepositBroker { get; set; }

        public static ResultData Create(List<ResponseActivityDepositBroker> activityDepositBroker)
        {
            if (!(activityDepositBroker?.Any()).GetValueOrDefault(false))
                return null;

            return new ResultData()
            {
                ActivityDepositBroker = activityDepositBroker?.Select(ResultActivityDepositBroker.Create).ToList()
            };
        }
    }
}