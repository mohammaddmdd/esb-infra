using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Bi.AccountBalanceHistory.Models
{
    public class ResultDataModel
    {

        public List<ResultListModel> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null || !response.Report.AnyNotNull())
                return null;

            return new ResultDataModel()
            {
                Result = response.Report.Select(r => new ResultListModel()
                {
                    BalanceDate =r.BALANCE_DATE, 
                    CurrencyId =r.CURRENCY_ID,
                    DepositNumber=r.DEPOSIT_NUMBER,
                    TotalAmount=r.TOTAL_AMOUNT,
                    TotalAmountEQ=r.TOTAL_AMOUNT_EQ

                }).ToList()
            };
        }
    }

    public class ResultListModel
    {
        public string DepositNumber { get; set; }
        public string BalanceDate { get; set; }
        public string CurrencyId { get; set; }
        public string TotalAmount { get; set; }
        public string TotalAmountEQ { get; set; }

       
    }
}
