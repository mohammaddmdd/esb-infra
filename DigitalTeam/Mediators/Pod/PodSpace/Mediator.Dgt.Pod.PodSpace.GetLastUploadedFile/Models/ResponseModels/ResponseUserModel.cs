using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResponseModels
{
    public class ResponseUser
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
        public List<string> Roles { get; set; }

    }
}
