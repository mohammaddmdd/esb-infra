using Mediator.Ex.Barat.BankTransferCode.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;


namespace Mediator.Ex.Barat.BankTransferCode.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SenderBranchSwiftCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CallReferenceId { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BaratCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransferType { get; set; }

        public long? TransferId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public CurrentOwnerInput CurrentOwner { get; set; }

        [JsonProperty(Required = Required.Always)]
        public NewOwnerInput NewOwner { get; set; }
    }
}
