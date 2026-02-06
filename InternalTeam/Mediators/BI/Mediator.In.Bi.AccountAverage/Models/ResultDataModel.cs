using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Bi.AccountAverage.Models
{
    public class ResultDataModel
    {

        public List<ResultData> Result { get; set; }

        public class ResultData
        {
            public string DepositNumber { get; set; }
            public string CurrencyId { get; set; }
            public string AverageTotalAmount { get; set; }
            public string AverageTotalAmountEQ { get; set; }
        }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null || !response.Report.AnyNotNull())
                return null;

            return new ResultDataModel()
            {
                Result = response.Report.Select(x => new ResultData
                {
                    DepositNumber = x?.deposit_number,
                    CurrencyId = x?.currency_id,
                    AverageTotalAmount = x?.avg_total_amount,
                    AverageTotalAmountEQ = x.avg_total_amount_eq
                }).ToList()
            };
        }
    }
}
