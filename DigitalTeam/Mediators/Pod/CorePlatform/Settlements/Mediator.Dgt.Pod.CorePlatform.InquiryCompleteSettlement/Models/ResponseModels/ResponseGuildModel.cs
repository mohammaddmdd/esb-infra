using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels
{
    public class ResponseGuild
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("imageInfo")]
        public ResponseGuildImageInfo ImageInfo { get; set; }

        [JsonProperty("selected")]
        public bool? Selected { get; set; }
    }
}