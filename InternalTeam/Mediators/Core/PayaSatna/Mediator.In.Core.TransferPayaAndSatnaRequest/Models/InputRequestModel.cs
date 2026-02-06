using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.TransferPayaAndSatnaRequest.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        public string SenderReturnDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string SourceDepNum { get; set; }

        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ReceiverName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ReceiverFamily { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DestinationIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string TransactionDate { get; set; }

        public string SourceTMBillNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Amount { get; set; }

        public string TransactionChannelType { get; set; }

        public bool? IsAutoVerify { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Description { get; set; }

        public string SrcComment { get; set; }

        public string DestComment { get; set; }

        public string TransactionBillNumber { get; set; }

        public string DetailType;

        public string CommissionDepositNumber { get; set; }

        public string IsGroupCT { get; set; }

        public string SenderName { get; set; }

        public string SenderFamily { get; set; }

        public string SentToCentralBankIban { get; set; }

        public string Address { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NationalCode { get; set; }

        public string MobileNumber { get; set; }

        public string Nationality { get; set; }

        public string PhoneNumber { get; set; }

        public string PostalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ShahabCode { get; set; }

        public string DestBankCode { get; set; }

        public string AsyncTrackerId { get; set; }

        public string IsFromBox { get; set; }
    }
}
