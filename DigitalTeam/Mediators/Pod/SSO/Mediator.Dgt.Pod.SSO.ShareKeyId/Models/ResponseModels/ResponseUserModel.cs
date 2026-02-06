using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.ShareKeyId.Models.ResponseModels
{
    public class ResponseUser
    {
        [JsonProperty("preferred_username")]
        public string PreferredUsername { get; set; }

        [JsonProperty("given_name")]
        public string GivenName { get; set; }

        [JsonProperty("family_name")]
        public string FamilyName { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("picture")]
        public string Picture { get; set; }
    }
}
