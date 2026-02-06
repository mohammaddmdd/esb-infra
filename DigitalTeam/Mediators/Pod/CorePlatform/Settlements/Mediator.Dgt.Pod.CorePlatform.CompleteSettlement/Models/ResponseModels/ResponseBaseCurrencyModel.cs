using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResponseModels
{
    public abstract class ResponseBaseCurrency
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }
}