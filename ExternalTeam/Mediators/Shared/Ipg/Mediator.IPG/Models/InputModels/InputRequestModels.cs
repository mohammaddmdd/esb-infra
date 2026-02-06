using Fanap.IPG.Common;
using IPG.CommonLibrary;
using Mediator.IPG.Models.Interfaces;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.IPG.Models.InputModels
{
    public class InputRequestBase
    {
    }

    public class InputRequestBody : IRequestBody
    {
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>3064")]
        public string SourceCardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>3064")]
        public string DestinationCardNumber { get; set; }

        public string MerchantCode { get; set; }

        public string TerminalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public ModernTerminal Terminal { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>3064")]
        public string ClientMobileNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientIP { get; set; }

        public string AppName { get; set; }

        public string ClientEmail { get; set; }

        public string ClientDeviceId { get; set; }

        public string ClientUserAgent { get; set; }

        public string ClientPlatform { get; set; }

        public Language Language { get; set; }

        public UiLanguages UiLanguage { get; set; }
    }
}
