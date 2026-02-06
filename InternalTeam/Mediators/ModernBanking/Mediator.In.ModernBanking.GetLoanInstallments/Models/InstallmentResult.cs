using System.Collections.Generic;

namespace Mediator.In.ModernBanking.GetLoanInstallments.Models
{
    public class InstallmentResult
    {
        public string RowNum { get; set; }
        public string DateOfInstallment { get; set; }
        public string Amount { get; set; }
        public string InterestAmount { get; set; }
        public string MainAmount { get; set; }
        public string PayAmount { get; set; }
        public string TotalRemain { get; set; }
        public string IsDelayedPayment { get; set; }
        public List<InstallmentPaymentsResult> InstallmentPayments { get; set; }
        public string RemainPenalty { get; set; }
        public string MainPenalty { get; set; }
        public string Status { get; set; }
        public string DateOfInstallmentObject { get; set; }
        public string RemainInstallmentAmount { get; set; }

    }

    public class InstallmentPaymentsResult
    {
        public string Amount { get; set; }
        public string Interest { get; set; }
        public string Penalty { get; set; }
        public string Date { get; set; }
        public string PaymentForType { get; set; }

    }
}