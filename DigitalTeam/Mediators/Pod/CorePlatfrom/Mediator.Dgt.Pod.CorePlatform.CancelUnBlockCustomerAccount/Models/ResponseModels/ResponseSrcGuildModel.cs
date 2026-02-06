using Newtonsoft.Json;
namespace Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models.ResponseModels
{
    public class ResponseSrcGuild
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
