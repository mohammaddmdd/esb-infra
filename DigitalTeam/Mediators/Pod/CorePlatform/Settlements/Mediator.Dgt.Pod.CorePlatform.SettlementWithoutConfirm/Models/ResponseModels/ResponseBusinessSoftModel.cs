using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.SettlementWithoutConfirm.Models.ResponseModels
{
    public class ResponseBusinessSoft
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("numOfProducts")]
        public long? NumOfProducts { get; set; }

        [JsonProperty("rate")]
        public ResponseRate Rate { get; set; }

        [JsonProperty("ssoId")]
        public string SsoId { get; set; }
    }
}