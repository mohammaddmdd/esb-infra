using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels
{
    public class ResponseUploader
    {
        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("ssoId")]
        public long? SsoId { get; set; }

        [JsonProperty("avatar")]
        public string Avatar { get; set; }

        [JsonProperty("personalNumber")]
        public long? PersonalNumber { get; set; }

        [JsonProperty("roles")]
        public List<string> Roles { get; set; }
    }
}