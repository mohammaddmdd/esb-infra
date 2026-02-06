using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.BusinessRule.WebService
{
    public class DeleteBusinessRuleItem
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), MediatorConsts.GuidError)]
        public string ItemId { get; set; }
    }
}
