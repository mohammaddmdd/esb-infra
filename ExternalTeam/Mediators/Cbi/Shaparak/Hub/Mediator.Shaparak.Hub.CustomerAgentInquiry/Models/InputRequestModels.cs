using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Shaparak.Hub.CustomerAgentInquiry.Models
{
    public class InputRequest
    {
        [JsonProperty("TrackingNumber", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:64)=>1114")]
        public string TrackingNumber { get; set; }

        [JsonProperty("ActionType", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:2)=>1194")]
        public int ActionType { get; set; }

        [JsonProperty("MainPersonType", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string MainPersonType { get; set; }

        [JsonProperty("MainNationalId", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(10:16)=>1114")]
        public string MainNationalId { get; set; }

        [JsonProperty("AgentPersonType", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int AgentPersonType { get; set; }

        [JsonProperty("AgentNationalId", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(10:16)=>1114")]
        public string AgentNationalId { get; set; }

        [JsonProperty("Iban")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(26:26)=>1114")]
        public string Iban { get; set; }

        [JsonProperty("Amount")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:18)=>1194")]
        public long? Amount { get; set; }

        [JsonProperty("Localization", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int Localization { get; set; }

        [JsonProperty("CellphoneNumber", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(11:11)=>1114")]
        public string CellphoneNumber { get; set; }

        [JsonProperty("AccessAddress", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(7:45)=>1114")]
        public string AccessAddress { get; set; }
    }
}
