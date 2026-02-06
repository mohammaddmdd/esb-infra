using System;
using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseRoot
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }
        [JsonProperty("primaryAmount")]
        public long? PrimaryAmount { get; set; }
        [JsonProperty("installments")]
        public List<ResponseInstallments> Installments { get; set; }//1
        [JsonProperty("preSettlements")]
        public List<ResponsePreSettlements> PreSettlements { get; set; }//1
        [JsonProperty("totalAmount")]
        public long? TotalAmount { get; set; }
        [JsonProperty("guarantorAmount")]
        public long? GuarantorAmount { get; set; }
        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }
        [JsonProperty("statusCode")]
        public string StatusCode { get; set; }
        [JsonProperty("business")]
        public ResponseBusiness Business { get; set; }//{10}
        [JsonProperty("user")]
        public ResponseDestUser User { get; set; }///{5}
        [JsonProperty("preSettlementInvoice")]
        public ResponsePrepaidInvoice PreSettlementInvoice { get; set; }//60//prepaidInvoice left behind
        [JsonProperty("active")]
        public bool? Active { get; set; }
        [JsonProperty("billNumber")]
        public string BillNumber { get; set; }
        [JsonProperty("persianCreationDate")]
        public string PersianCreationDate { get; set; }
        [JsonProperty("prepaidInvoice")]
        public ResponsePrepaidInvoice PrepaidInvoice { get; set; }
        [JsonProperty("subjectInvoice")]
        public ResponsePrepaidInvoice SubjectInvoice { get; set; }//left behind
        [JsonProperty("plan")]
        public ResponsePlan Plan { get; set; }
        [JsonProperty("contract")]
        public ResponseContract Contract { get; set; }
        [JsonProperty("assuranceNumber")]
        public string AssuranceNumber { get; set; }
        [JsonProperty("assuranceIdentifier")]
        public string AssuranceIdentifier { get; set; }
        [JsonProperty("clearInstallmentToolId")]
        public string ClearInstallmentToolId { get; set; }
        [JsonProperty("clearInstallmentToolCode")]
        public string ClearInstallmentToolCode { get; set; }
        [JsonProperty("settledDate")]
        public long? SettledDate { get; set; }
        [JsonProperty("canceledDate")]
        public long? CanceledDate { get; set; }
        [JsonProperty("transferToFollowerSrv")]
        public ResponseTransferToFollowerSrv TransferToFollowerSrv { get; set; }//{12}
        [JsonProperty("breathingPeriodType")]
        public string BreathingPeriodType { get; set; }
        [JsonProperty("breathingPeriodCount")]
        public long? BreathingPeriodCount { get; set; }
        [JsonProperty("createdOffline")]
        public bool? CreatedOffline { get; set; }
        [JsonProperty("totalPreSettlementAmount")]
        public decimal? TotalPreSettlementAmount { get; set; }
        [JsonProperty("paymentNumber")]
        public string PaymentNumber { get; set; }
        [JsonProperty("extendedCount")]
        public long? ExtendedCount { get; set; }
        [JsonProperty("bankLoanAccountNumber")]
        public string BankLoanAccountNumber { get; set; }
        [JsonProperty("commissionInvoice")]
        public CommissionInvoice CommissionInvoice { get; set; }//{7}
        [JsonProperty("creditCardPaymentDetailSrv")]
        public ResponseCreditCardPaymentDetailSrv CreditCardPaymentDetailSrv { get; set; }//		{13}
    }
}
