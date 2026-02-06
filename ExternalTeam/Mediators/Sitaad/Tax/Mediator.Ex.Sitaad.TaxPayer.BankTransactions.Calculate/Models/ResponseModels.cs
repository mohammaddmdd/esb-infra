using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Calculate.Models.SubModels;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Calculate.Models
{
    public class Response
    {
        public List<TaxPayerInputData> OmourMaliatiInputData { get; set; }

        public TaxRequestClaim TaxRequestClaim { get; set; }
    }
}
