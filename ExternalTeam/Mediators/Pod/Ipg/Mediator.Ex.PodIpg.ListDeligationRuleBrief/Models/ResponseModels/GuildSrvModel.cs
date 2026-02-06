using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels
{
    public class GuildSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("imageInfo")]
        public ImageInfoSrv ImageInfo { get; set; }

        [JsonProperty("selected")]
        public bool? Selected { get; set; }
    }
}
