using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pol.PolDebtorTransactionReport.Models
{
    public class ResultData
    {
        public List<Transaction> Transactions { get; set; }
        public static ResultData Set(List<PolDebtorTransactionReportServiceVO> response)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                Transactions = response.Select(c => Transaction.Set(c)).ToList()
            };
        }
    }
}
