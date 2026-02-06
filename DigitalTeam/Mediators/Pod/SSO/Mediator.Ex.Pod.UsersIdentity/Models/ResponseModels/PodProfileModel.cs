using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels
{
    public class ResponsePodProfile
    {
        [JsonProperty("preferred_username")]
        public string PreferredUsername { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("given_name")]
        public string GivenName { get; set; }

        [JsonProperty("family_name")]
        public string FamilyName { get; set; }

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; }

        [JsonProperty("phone_number_verified")]
        public bool? PhoneNumberVerified { get; set; }

        [JsonProperty("phone_number_pending")]
        public string PhoneNumberPending { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("email_verified")]
        public bool? EmailVerified { get; set; }

        [JsonProperty("email_pending")]
        public string EmailPending { get; set; }

        [JsonProperty("email_system")]
        public string EmailSystem { get; set; }

        [JsonProperty("picture")]
        public string Picture { get; set; }

        [JsonProperty("user_metadata")]
        public string UserMetadata { get; set; }

        [JsonProperty("roles")]
        public List<object> Roles { get; set; }

        [JsonProperty("nationalcode")]
        public string NationalCode { get; set; }

        [JsonProperty("nationalcode_verified")]
        public bool? NationalCodeVerified { get; set; }

        [JsonProperty("hasPassword")]
        public bool? HasPassword { get; set; }

        [JsonProperty("referrerId")]
        public long? ReferrerId { get; set; }

        [JsonProperty("creatorId")]
        public long? CreatorId { get; set; }

        [JsonProperty("email_verifiers")]
        public List<object> EmailVerifiers { get; set; }

        [JsonProperty("phone_number_verifiers")]
        public List<object> PhoneNumberVerifiers { get; set; }

        [JsonProperty("nationalcode_verifiers")]
        public List<object> NationalCodeVerifiers { get; set; }

        [JsonProperty("physical_verifiers")]
        public List<object> PhysicalVerifiers { get; set; }

        [JsonProperty("updated_at")]
        public long? UpdatedAt { get; set; }

        [JsonProperty("legalInfo")]
        public ResponseLegalInfo LegalInfo { get; set; }

        [JsonProperty("scope")]
        public string Scope { get; set; }

        [JsonProperty("birthdate")]
        public string BirthDate { get; set; }

        [JsonProperty("zoneinfo")]
        public string ZoneInfo { get; set; }

        [JsonProperty("thingInfo")]
        public ResponseThingInfo ThingInfo { get; set; }

        [JsonProperty("client_metadata")]
        public string ClientMetadata { get; set; }

        [JsonProperty("signatureImage")]
        public string SignatureImage { get; set; }
    }
}
