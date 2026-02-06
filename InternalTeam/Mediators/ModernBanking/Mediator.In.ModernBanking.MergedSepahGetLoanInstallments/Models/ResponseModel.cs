using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.MergedSepahGetLoanInstallments.Models
{
    public class ResponseModel
    {
        [JsonProperty("bankExclusiveStatusCode")]
        public string BankExclusiveStatusCode { get; set; }

        [JsonProperty("bankExclusiveStatusName")]
        public string BankExclusiveStatusName { get; set; }

        [JsonProperty("transactionDate")]
        public string TransactionDate { get; set; }

        [JsonProperty("results")]
        public Result[] Results { get; set; }
    }

    public class Result
    {
        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [JsonProperty("installmentAmount")]
        public string InstallmentAmount { get; set; }

        [JsonProperty("installmentRatioFromOrigin")]
        public string InstallmentRatioFromOrigin { get; set; }

        [JsonProperty("installmentRatioFromCommission")]
        public string InstallmentRatioFromCommission { get; set; }

        [JsonProperty("delay")]
        public string Delay { get; set; }

        [JsonProperty("paidAmount")]
        public string PaidAmount { get; set; }

        [JsonProperty("paymentDate")]
        public string PaymentDate { get; set; }
    }
}
