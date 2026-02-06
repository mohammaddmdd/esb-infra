using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.ChakadApp.ChequeIssueInquiry.Models.SubModels
{
    public class ResultData
    {
        public List<TransactionData> Transactions { get; set; }

        public static ResultData Set(List<IGrouping<string, Response>> response)
        {
            if (response is null || !response.Any())
                return null;

            return new ResultData
            {
                Transactions = response.Select(s => TransactionData.Set(s.Key, s)).ToList()
            };
        }
    }
}
