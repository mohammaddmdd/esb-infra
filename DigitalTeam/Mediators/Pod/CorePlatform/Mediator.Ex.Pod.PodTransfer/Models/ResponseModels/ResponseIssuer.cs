using Newtonsoft.Json;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResponseModels
{
    public class ResponseIssuer
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("ssoId")]
        public string SsoId { get; set; }

        [JsonProperty("ssoIssuerCode")]
        public long? SsoIssuerCode { get; set; }
    }
}
