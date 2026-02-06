using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Models.SubModels
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public List<DetailResult> Details { get; set; }

        public TaxRequestClaim Claim { get; set; }

        public static ResultData Create(Response response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                Details = response.Result.Data.Details.Select(DetailResult.Create).ToList(),
                ReferenceNumber = response.Result.Data.ReferenceNumber
            };
        }
    }
}