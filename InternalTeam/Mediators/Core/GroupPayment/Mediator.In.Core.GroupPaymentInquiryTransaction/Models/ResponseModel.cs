using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;


namespace Mediator.In.Core.GroupPaymentInquiryTransaction.Models
{
    public class ResponseModel
    {
        [JsonProperty("CustomerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("LineCount")]
        public string LineCount { get; set; }
        [JsonProperty("ErrorCount")]
        public string ErrorCount { get; set; }
        [JsonProperty("TotalAmount")]
        public string TotalAmount { get; set; }

        [JsonProperty("ProgressState")]
        public ProgressState ProgressState { get; set; }
        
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
        [JsonProperty("RecordErrorsList")]
        public string RecordErrorsList { get; set; }
        [JsonProperty("TransactionId")]
        public string TransactionId { get; set; }
        [JsonProperty("ThresholdAmount")]
        public long? ThresholdAmount { get; set; }
        [JsonProperty("TransactionStatus")]
        public TransactionState TransactionStatus { get; set; }
        [JsonProperty("DateTime")]
        public string DateTime { get; set; }
        [JsonProperty("IsSuccess")]
        public string IsSuccess { get; set; }
        [JsonProperty("RsCode")]
        public string RsCode { get; set; }
        [JsonProperty("Message")]
        public string Message { get; set; }
    }
}
