using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Switch.PaymentReport
{
    public class ResponseModel
    {
        [JsonProperty(PropertyName = "responseCode")]
        public string ResponseCode { get; set; }

        [JsonProperty(PropertyName = "data")]
        public List<PayOrderResponseModel> Data { get; set; }
    }
    public class PayOrderResponseModel
    {
        [JsonProperty(PropertyName = "transactionDate")]
        public string TransactionDate { get; set; }
        [JsonProperty(PropertyName = "networkRefId")]
        public string ReferenceNumber { get; set; }
        [JsonProperty(PropertyName = "srcTrnseqcntr")]
        public string SequenceNumber { get; set; }
        [JsonProperty(PropertyName = "cardNumber")]
        public string SourceCartNumber { get; set; }
        [JsonProperty(PropertyName = "secoundCardNumber")]
        public string DestinationCardNumber { get; set; }
        [JsonProperty(PropertyName = "amount")]
        public string Amount { get; set; }
        [JsonProperty(PropertyName = "terminalTypeCode")]
        public string TerminalType { get; set; }
        [JsonProperty(PropertyName = "isSuccess")]
        public string IsSuccess { get; set; }
        [JsonProperty(PropertyName = "transactionTypeId")]
        public string TransactionType { get; set; }
        public string SourceDescription { get; set; }
        public string DestinationDescription { get; set; }
        [JsonProperty(PropertyName = "charge")]
        public string PinCharge { get; set; }
        [JsonProperty(PropertyName = "thirdName")]
        public string CompanyName { get; set; }
        [JsonProperty(PropertyName = "topup")]
        public string TopUpPin { get; set; }
        [JsonProperty(PropertyName = "billId")]
        public string BillId { get; set; }
        [JsonProperty(PropertyName = "billPaymentId")]
        public string BillPaymentId { get; set; }
        [JsonProperty(PropertyName = "billOrganizationName")]
        public string BillOrganizationName { get; set; }
        [JsonProperty(PropertyName = "cardHolderName")]
        public string CardHolderName { get; set; }
        [JsonProperty(PropertyName = "cardHolderFamily")]
        public string CardHolderFamily { get; set; }
        [JsonProperty(PropertyName = "cardHolderNameAndFamily")]
        public string CardHolderNameAndFamily { get; set; }
    }
}