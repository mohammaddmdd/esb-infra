using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Result.Models.SubModels
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public List<DetailResult> Details { get; set; }

        public TaxRequestClaim Claim { get; set; }
    }
}
