using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models.ResponseModels
{
    public class ResponseBlockedUserTest
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("ssoId")]
        public string SsoId { get; set; }

        [JsonProperty("ssoIssuerCode")]
        public long? SsoIssuerCode { get; set; }

        [JsonProperty("profileImage")]
        public string ProfileImage { get; set; }
    }
}