using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Calculate.Models.SubModels;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Calculate.Models
{
    public class InputRequest
    {
        public List<TaxPayerInputData> OmurMaliatiInputData { get; set; }

        public TaxRequestClaim TaxRequestClaim { get; set; }
    }
}
