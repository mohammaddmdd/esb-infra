using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models.ResponseModels
{
    public class ResponseCountry
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }
}
