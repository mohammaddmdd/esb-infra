using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.ModernBanking.CreateCampaignByOrganization.Models
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Name { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD HH:MM:SS)")]
        public string ExpireDate { get; set; }
        public string Description { get; set; }
        public List<string> Deposits { get; set; }
        [JsonProperty(Required = Required.Always)]
        public List<Limitation> Limitations { get; set; }

    }

    public class Limitation
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Value { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ActionType { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string PeriodType { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ValueType { get; set; }
    }
}
