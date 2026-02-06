using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models.ResponseModels
{
    public class ResponseState
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
