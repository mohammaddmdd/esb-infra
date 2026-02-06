using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models.ResponseModels
{
    public class ResponseCity
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
