using Mediator.Dgt.ModernBanking.VBank.InquiryDepositBroker.Models.ResponseModels;
using Mediator.Dgt.ModernBanking.VBank.InquiryDepositBroker.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryDepositBroker.Models
{
    internal class ResultData
    {
        public List<ResultDepositBroker> DepositBrokers { get; set; }

        public static ResultData Create(List<ResponseDepositBroker> depositBrokers)
        {
            if (!(depositBrokers?.Any()).GetValueOrDefault(false))
                return null;

            return new ResultData()
            {
                DepositBrokers = depositBrokers?.Select(ResultDepositBroker.Create).ToList()
            };
        }
    }
}