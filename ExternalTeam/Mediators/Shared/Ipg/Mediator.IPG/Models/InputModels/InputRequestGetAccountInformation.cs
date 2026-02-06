using Newtonsoft.Json;
using IPG.CommonLibrary;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.IPG.Models.InputModels
{
    public class InputRequestGetAccountInformation : BaseInputRequest
    {
        public new string MerchantCode { get; set; }

        public new string TerminalCode { get; set; }

        public new string AppName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationAccountNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardNumber { get; set; }

        public Language Language { get; set; }

        public new long Amount { get; set; } = 0;
    }
}
