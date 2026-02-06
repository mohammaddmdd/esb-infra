using System;

namespace Mediator.In.ModernBanking.PayInstallment.Models
{

    public class ResultDataModel
    {
        public string RequestId { get; set; }
        public string SourceDepositNumber { get; set; }
        public string PaidAmount { get; set; }
        public string TransactionDate { get; set; }
        public string LoanNumber { get; set; }

    }
}


