using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetProfiles.Models.ResponseModels
{
    internal class ResponseSecondaryProfilesContactInfo
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        [JsonProperty("ssoId")]
        public long? SsoId { get; set; }

        [JsonProperty("inherited")]
        public bool? Inherited { get; set; }

        [JsonProperty("originLevel")]
        public string OriginLevel { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
    }
}
