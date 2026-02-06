using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Result.Models.SubModels
{
    public class DetailResult
    {
        public long? Id { get; set; }

        public string CreateDate { get; set; }

        public string State { get; set; }

        public List<MessageResult> Message { get; set; }        
    }
}
