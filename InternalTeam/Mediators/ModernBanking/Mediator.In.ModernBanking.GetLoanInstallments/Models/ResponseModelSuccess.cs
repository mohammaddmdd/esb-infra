using System.Collections.Generic;

namespace Mediator.In.ModernBanking.GetLoanInstallments.Models
{
    public class ResponseModelSuccess
    {
        public List<Installment> Installments { get; set; }
        public int InstallmentsCount { get; set; }
        public int InstallmentsPageSize { get; set; }
        public bool IsPaid { get; set; }

    }
    public class Installment
    {
        public int RowNum { get; set; }
        public string DateOfInstallment { get; set; }
        public decimal Amount { get; set; }
        public decimal InterestAmount { get; set; }
        public decimal MainAmount { get; set; }
        public decimal PayAmount { get; set; }
        public decimal TotalRemain { get; set; }
        public bool IsDelayedPayment { get; set; }
        public List<InstallmentPayments> InstallmentPayments { get; set; }
        public decimal RemainPenalty { get; set; }
        public decimal MainPenalty { get; set; }
        public string Status { get; set; }
        public string DateOfInstallmentObject { get; set; }
        public decimal RemainInstallmentAmount { get; set; }

    }
    public class InstallmentPayments
    {
        public decimal Amount { get; set; }
        public decimal Interest { get; set; }
        public decimal Penalty { get; set; }
        public string Date { get; set; }
        public string PaymentForType { get; set; }

    }

}
