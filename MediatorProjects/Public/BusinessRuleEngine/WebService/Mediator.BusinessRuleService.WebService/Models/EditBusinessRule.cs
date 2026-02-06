using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.BusinessRule.WebService
{
    public class EditBusinessRule 
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), MediatorConsts.GuidError)]
        public string RuleId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string Title { get; set; }
        public string GeneralError { get; set; }
        public string SpecialError { get; set; }
        [JsonProperty(Required = Required.Always)]
        public bool IsActive { get; set; }
        public int ErrorStatusCode { get; set; }

    }
}
