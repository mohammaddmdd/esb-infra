using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels;

namespace Mediator.Shaparak.Hub.ValidatePaymentConditions.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:64)=>1114")]
        public string TrackingNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:2)=>1194")]
        public int ActionType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(1:1)=>1114")]
        public string MainPersonType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string MainNationalId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int? AgentPersonType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(10:16)=>1114")]
        public string AgentNationalId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(26:26)=>1114")]
        public string Iban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:18)=>1194")]
        public long Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:2)=>1194")]
        public int PaymentInstrumentType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(1:50)=>1114")]
        public string PaymentInstrumentId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<SignerInputRequest> Signers { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int Localization { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(11:11)=>1114")]
        public string CellphoneNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(7:45)=>1114")]
        public string AccessAddress { get; set; }
    }
}
