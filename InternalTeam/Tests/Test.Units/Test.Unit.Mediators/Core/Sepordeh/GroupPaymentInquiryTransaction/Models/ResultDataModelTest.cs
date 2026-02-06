using Newtonsoft.Json;
using System;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.ComponentModel;
using Mediator.In.Core.GroupPaymentInquiryTransaction.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiryTransaction.Models
{
    public class ResultDataModelTest
    {
        private string progressState;
        private int progressStateValue;

        [JsonProperty("DateTime")]
        public string DateTime { get; set; }
        [JsonProperty("CustomerNumber")]
        public string CustomerNumber { get; set; }
        [JsonProperty("State")]
        public string State { get; set; }
        [JsonProperty("Description")]
        public string Description { get; set; }
        [JsonProperty("LineCount")]
        public string LineCount { get; set; }
        [JsonProperty("TotalAmount")]
        public string TotalAmount { get; set; }
        [JsonProperty("TotalCommissionACHAmount")]
        public string TotalCommissionACHAmount { get; set; }
        [JsonProperty("TotalCommissionSatnaAmount")]
        public string TotalCommissionSatnaAmount { get; set; }
        [JsonProperty("IsValidChecksum")]
        public string IsValidChecksum { get; set; }
        [JsonProperty("ProgressState")]
        public string ProgressState {
            get
            {
                ProgressStateDescription = ((ProgressStateEnum)progressStateValue).GetEnumDescription(); 
                return this.progressState;
            }
            set
            {
                this.progressState = Enum.GetName(typeof(ProgressStateEnum), value.ToSafeInt());
                progressStateValue = value.ToSafeInt();
            }

        }
        public string ProgressStateDescription { get; set; }
        [JsonProperty("SourceDeposit")]
        public string SourceDeposit { get; set; }
        [JsonProperty("RefundDeposit")]
        public string RefundDeposit { get; set; }
        [JsonProperty("DiscountPercent")]
        public string DiscountPercent { get; set; }
        [JsonProperty("SourceDepositCommission")]
        public string SourceDepositCommission { get; set; }
        [JsonProperty("Checksum")]
        public string Checksum { get; set; }
        [JsonProperty("ErrorFilePath")]
        public string ErrorFilePath { get; set; }
        [JsonProperty("TransactionId")]
        public string TransactionId { get; set; }
        [JsonProperty("IsSuccess")]
        public string IsSuccess { get; set; }
        [JsonProperty("RsCode")]
        public string RsCode { get; set; }
        [JsonProperty("Message")]
        public string Message { get; set; }
    }
}
