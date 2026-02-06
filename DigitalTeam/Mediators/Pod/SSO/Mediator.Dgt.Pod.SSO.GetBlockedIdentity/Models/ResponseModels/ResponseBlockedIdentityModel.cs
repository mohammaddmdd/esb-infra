using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Models.ResponseModels
{
    public class ResponseBlockedIdentity
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("preferred_username")]
        public string PreferredUsername { get; set; }

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("national_code")]
        public string NationalCode { get; set; }
    }
}