using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResponseModels
{
    public class ResponseCallBackUri
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        [JsonProperty("business")]
        public ResponseBusiness Business { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("active")]
        public bool? Active { get; set; }
    }
}
