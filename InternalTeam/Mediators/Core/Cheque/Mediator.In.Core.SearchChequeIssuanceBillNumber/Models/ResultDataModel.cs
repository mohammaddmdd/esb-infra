using Mediator.In.Core.SearchChequeIssuanceBillNumber.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchChequeIssuanceBillNumber.Models
{
    public class ResultData
    {
        public List<ResultSearchChequeBillNumber> SearchChequeBillNumber { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                SearchChequeBillNumber = response.ApiChequeIssuanceRequestDepositBillNumberVO?.Select(ResultSearchChequeBillNumber.Create).ToList()
            };
        }
    }
}