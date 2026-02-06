using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.ShareKeyId.Models.ResponseModels
{
    public class ResponseShareClient
    {
        [JsonProperty("clientId")]
        public string ClientId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }
    }
}
