using System.Collections.Generic;
using System.Diagnostics.Contracts;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.DomainModels
{
    public class SearchLoanFile
    {
        public string Number { get; set; }
        public string Title { get; set; }
        public string RequestDate { get; set; }
        public string GrantDate { get; set; }
        public string EndDate { get; set; }
        public string InstallmentCount { get; set; }
        public string RequestedDuration { get; set; }
        public string ApprovedDuration { get; set; }
        public string LoanTypeCode { get; set; }
        public string LoanTypeName { get; set; }
        public string RequestedAmount { get; set; }
        public string ApprovedAmount { get; set; }
        public string DebtAmount { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string FileState { get; set; }
        public string FileStatus { get; set; }
        public string PayedAmount { get; set; }
        public string RemainingMainAmount { get; set; }
        public string FirstUnPayedInstallmentNumber { get; set; }
        public string DeliveryDateFirstUnPayedInstallment { get; set; }
        public string DiscountAmount { get; set; }
        public List<InstallmentVO> InstallmentDetails { get; set; }
    }
    public class InstallmentVO
    {
        [JsonProperty("IsAfterDelivery")]
        public bool IsAfterDelivery { get; set; }
        [JsonProperty("IsOverUsance")]
        public bool IsOverUsance { get; set; }
        [JsonProperty("IsDoubtful")]
        public bool IsDoubtful { get; set; }
        [JsonProperty("IsPostPoned")]
        public bool IsPostPoned { get; set; }
        [JsonProperty("Amount")]
        public string Amount { get; set; }
        [JsonProperty("Interest")]
        public string Interest { get; set; }
        [JsonProperty("Penalty")]
        public string Penalty { get; set; }
        [JsonProperty("IsPayed")]
        public bool IsPayed { get; set; }
        [JsonProperty("PaymentStatus")]
        public string PaymentStatus { get; set; }
        [JsonProperty("DeliveryDate")]
        public string DeliveryDate { get; set; }
        [JsonProperty("InstallmentPenalty")]
        public string InstallmentPenalty { get; set; }
        [JsonProperty("InstallmentNumber")]
        public string InstallmentNumber { get; set; }
        [JsonProperty("InstallmentPayments")]
        public List<InstallmentPaymentVO> InstallmentPayments { get; set; }
    }
    public class InstallmentPaymentVO
    {
        [JsonProperty("Amount")]
        public string Amount { get; set; }
        [JsonProperty("Interest")]
        public string Interest { get; set; }
        [JsonProperty("Penalty")]
        public string Penalty { get; set; }
        [JsonProperty("Date")]
        public string Date { get; set; }
        [JsonProperty("PaymentForType")]
        public string PaymentForType { get; set; }
        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }
    }
}
