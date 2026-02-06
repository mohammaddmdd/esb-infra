using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.InquiryEventActions.Models.ResponseModels
{
    public class ResponsePushMetadata
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("appId")]
        public string AppId { get; set; }

        [JsonProperty("platforms")]
        public List<string> Platforms { get; set; }
    }
}
