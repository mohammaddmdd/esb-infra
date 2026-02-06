using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseInstallments
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("amount")]
        public long? Amount { get; set; }
        [JsonProperty("remainAmount")]
        public long? RemainAmount { get; set; }
        [JsonProperty("interestAmount")]
        public long? InterestAmount { get; set; }
        [JsonProperty("remainInterestAmount")]
        public long? RemainInterestAmount { get; set; }
        [JsonProperty("commissionAmount")]
        public long? CommissionAmount { get; set; }
        [JsonProperty("remainCommissionAmount")]
        public long? RemainCommissionAmount { get; set; }
        [JsonProperty("dueDate")]
        public long? DueDate { get; set; }
        [JsonProperty("installmentId")]
        public long? InstallmentId { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
        [JsonProperty("relatedInvoices")]
        public List<ResponseCustomerInvoice> RelatedInvoices { get; set; }
        [JsonProperty("loanSrv")]
        public ResponseLoanSrv LoanSrv { get; set; }
        [JsonProperty("deferredDate")]
        public long? DeferredDate { get; set; }
    }
}
