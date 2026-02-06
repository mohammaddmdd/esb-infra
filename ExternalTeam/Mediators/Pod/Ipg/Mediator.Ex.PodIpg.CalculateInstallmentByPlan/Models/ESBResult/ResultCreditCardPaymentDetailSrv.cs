namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultCreditCardPaymentDetailSrv
    {
        public decimal? PrevSurchargeAndLtInterest { get; set; }
        public decimal? OldFee { get; set; }
        public decimal? OldInterest { get; set; }
        public decimal? DueInterest { get; set; }
        public decimal? OldCredit { get; set; }
        public decimal? CurrentSurchargeAndLateInterest { get; set; }
        public decimal? CurrentFee { get; set; }
        public decimal? CurrentInterest { get; set; }
        public decimal? CurrentCredit { get; set; }
        public decimal? InstallmentAfterDueDate { get; set; }
        public decimal? InstallmentBeforeDueDate { get; set; }
        public decimal? BeforeDueDateInterest { get; set; }
        public decimal? MinimumPayment { get; set; }
    }
}
