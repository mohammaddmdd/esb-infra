using Newtonsoft.Json;

namespace Mediator.ModernBanking.TransferRuleAccess
{
    class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public int UserAccessId { get; set; }
    }
}
