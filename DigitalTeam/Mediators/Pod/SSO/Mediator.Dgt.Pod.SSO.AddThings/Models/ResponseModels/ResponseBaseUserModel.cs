using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.AddThings.Models.ResponseModels
{
    public abstract class ResponseBaseUser
    {
        [JsonProperty("preferred_username")]
        public string PreferredUsername { get; set; }

        [JsonProperty("given_name")]
        public string GivenName { get; set; }

        [JsonProperty("family_name")]
        public string FamilyName { get; set; }

        [JsonProperty("phone_number_verified")]
        public bool? PhoneNumberVerified { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("picture")]
        public string Picture { get; set; }

        [JsonProperty("email_verified")]
        public bool? EmailVerified { get; set; }

        [JsonProperty("nationalcode_verified")]
        public bool? NationalCodeVerified { get; set; }

        [JsonProperty("serial_verified")]
        public bool? SerialVerified { get; set; }

        [JsonProperty("physical_verified")]
        public bool? PhysicalVerified { get; set; }

        [JsonProperty("hasPassword")]
        public bool? HasPassword { get; set; }
    }
}
