using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.ManageLastCirculation.Models
{
    public class Result
    {
        public string TransactionNumber { get; set; }
        public string Amount { get; set; }
        public string AccountAmount { get; set; }
        public string Date { get; set; }
        public string CurrencyName { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public string Debtor { get; set; }

    }
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }

        public static ResultDataModel Create(TopTenCirculationReturnVO response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                Result = response.TopTenCirculationVOs?.TopTenCirculationVO?.Select(x => new Result()
                {
                    TransactionNumber = x.TransactionNumber,
                    Amount = x.Amount,
                    AccountAmount = x.AccountAmount,
                    Date = x.Date,
                    CurrencyName = x.CurrencyName,
                    BranchName = x.BranchName,
                    BranchCode = x.BranchCode,
                    Debtor = x.Debtor,
                }).ToList()
            };
        }
    }
}