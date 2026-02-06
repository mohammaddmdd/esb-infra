using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.PodUploadFile.Models
{
    public class UserResponse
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

    public class UserResult
    {
        public string Username { get; set; }

        public string Name { get; set; }

        public long? SsoId { get; set; }

        public string Avatar { get; set; }

        public List<string> Roles { get; set; }       
    }
}
