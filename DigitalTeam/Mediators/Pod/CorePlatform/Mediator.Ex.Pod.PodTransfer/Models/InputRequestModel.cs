using Mediator.Ex.Pod.PodTransfer.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Pod.PodTransfer.Models
{
    public class InputRequestBase //InputRequestBase
    {
        public string SrcUserId { get; set; }

        public string SrcDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ToolCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ToolId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        public string Description { get; set; }

        public string SrcToolCode { get; set; }

        public string SrcToolId { get; set; }

        public string DetailType { get; set; }

        public string PaymentId { get; set; }

        public InputExtraInfo ExtraInfo { get; set; }

        public bool Reversible { get; set; } = true;
    }
}