using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.SaveRequest.Models
{
    public class RegisterC2CMessageInputRequestModel : InputRequestModel
    {
        [JsonProperty("customerNumber", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CustomerNumber { get; set; }

        [JsonProperty("amount", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Amount { get; set; }

        [JsonProperty("senderReturnDepositNumber", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SenderReturnDepositNumber { get; set; }

        [JsonProperty("sourceDepNum", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceDepNum { get; set; }

        [JsonProperty("transactionBillNumber")]
        public string TransactionBillNumber { get; set; }

        [JsonProperty("destinationIban", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationIban { get; set; }

        [JsonProperty("receiverLastName", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ReceiverLastName { get; set; }

        [JsonProperty("receiverName", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ReceiverName { get; set; }

        [JsonProperty("description", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Description { get; set; }

        [JsonProperty("signatureImage")]
        public string SignatureImage { get; set; }

        [JsonProperty("commissionDepositNumber")]
        public string CommissionDepositNumber { get; set; }

        [JsonProperty("detailType")]
        public string DetailType { get; set; }

        [JsonProperty("dueDate", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)")]
        public string DueDate { get; set; }
    }
}
