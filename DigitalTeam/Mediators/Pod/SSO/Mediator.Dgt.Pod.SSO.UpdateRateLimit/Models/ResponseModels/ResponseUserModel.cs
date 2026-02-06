using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.UpdateRateLimit.Models.ResponseModels
{
    public class ResponseUser
    {
        [JsonProperty("email_verified")]
        public bool? EmailVerified { get; set; }

        [JsonProperty("family_name")]
        public string FamilyName { get; set; }

        [JsonProperty("given_name")]
        public string GivenName { get; set; }

        [JsonProperty("hasPassword")]
        public bool? HasPassword { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("nationalcode_verified")]
        public bool? NationalCodeVerified { get; set; }

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; }

        [JsonProperty("phone_number_verified")]
        public bool? PhoneNumberVerified { get; set; }

        [JsonProperty("picture")]
        public string Picture { get; set; }

        [JsonProperty("preferred_username")]
        public string PreferredUsername { get; set; }

        [JsonProperty("serial_verified")]
        public bool? SerialVerified { get; set; }

        [JsonProperty("nationalcode_serial_verified")]
        public bool? NationalCodeSerialVerified { get; set; }

        [JsonProperty("physical_verified")]
        public bool? PhysicalVerified { get; set; }
    }
}
