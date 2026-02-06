using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResponseModels
{
    public class ResponseGuildCode
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("imageInfo")]
        public ResponseImageInfo ImageInfo { get; set; }

        [JsonProperty("selected")]
        public bool? Selected { get; set; }

    }
}
