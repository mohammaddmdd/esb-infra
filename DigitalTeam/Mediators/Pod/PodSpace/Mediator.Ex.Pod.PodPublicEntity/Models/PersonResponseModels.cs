using Newtonsoft.Json;

namespace Mediator.Ex.Pod.PodPublicEntity.Models
{
    public class PersonResponse
    {
        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("ssoId")]
        public long? SsoId { get; set; }

        [JsonProperty("avatar")]
        public string Avatar { get; set; }

        [JsonProperty("roles")]
        public string[] Roles { get; set; }
    }
}
