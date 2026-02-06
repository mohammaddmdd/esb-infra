using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.BusinessRule.WebService
{
    public class EditBusinessRuleItem
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), MediatorConsts.GuidError)]
        public string ItemId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), MediatorConsts.GuidError)]
        public string OperatorId { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int InputPlace { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string InputSelectorString { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string ExpectedValue { get; set; }
        public int ErrorStatusCode { get; set; }
        public string GeneralError { get; set; }
        public string SpecialError { get; set; }
        public bool IsActive { get; set; }
        public bool IsMandetory { get; set; }

    }
}
