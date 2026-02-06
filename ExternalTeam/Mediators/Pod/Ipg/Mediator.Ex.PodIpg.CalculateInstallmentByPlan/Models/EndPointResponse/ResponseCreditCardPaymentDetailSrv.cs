using Newtonsoft.Json;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseCreditCardPaymentDetailSrv
    {
        [JsonProperty("prevSurchargeAndLtInterest")]
        public decimal? PrevSurchargeAndLtInterest { get; set; }
        [JsonProperty("oldFee")]
        public decimal? OldFee { get; set; }
        [JsonProperty("oldInterest")]
        public decimal? OldInterest { get; set; }
        [JsonProperty("dueInterest")]
        public decimal? DueInterest { get; set; }
        [JsonProperty("oldCredit")]
        public decimal? OldCredit { get; set; }
        [JsonProperty("currentSurchargeAndLateInterest")]
        public decimal? CurrentSurchargeAndLateInterest { get; set; }
        [JsonProperty("currentFee")]
        public decimal? CurrentFee { get; set; }
        [JsonProperty("currentInterest")]
        public decimal? CurrentInterest { get; set; }
        [JsonProperty("currentCredit")]
        public decimal? CurrentCredit { get; set; }
        [JsonProperty("installmentAfterDueDate")]
        public decimal? InstallmentAfterDueDate { get; set; }
        [JsonProperty("installmentBeforeDueDate")]
        public decimal? InstallmentBeforeDueDate { get; set; }
        [JsonProperty("beforeDueDateInterest")]
        public decimal? BeforeDueDateInterest { get; set; }
        [JsonProperty("minimumPayment")]
        public decimal? MinimumPayment { get; set; }
    }
}
