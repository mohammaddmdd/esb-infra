using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels;

namespace Mediator.Ex.Pod.UsersIdentity.Models
{
    public class Response
    {
        [JsonProperty("preferred_username")]
        public string PreferredUserName { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("sub")]
        public string Sub { get; set; }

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

        [JsonProperty("user_metadata")]
        public string UserMetadata { get; set; }

        [JsonProperty("roles")]
        public List<object> Roles { get; set; }

        [JsonProperty("nationalcode")]
        public string NationalCode { get; set; }

        [JsonProperty("nationalcode_verified")]
        public bool? NationalCodeVerified { get; set; }

        [JsonProperty("foreigncode")]
        public string ForeignCode { get; set; }

        [JsonProperty("foreigncode_verified")]
        public bool? ForeignCodeVerified { get; set; }

        [JsonProperty("exchangecode")]
        public string ExchangeCode { get; set; }

        [JsonProperty("exchangecode_verified")]
        public bool? ExchangeCodeVerified { get; set; }

        [JsonProperty("sejamcode")]
        public string SejamCode { get; set; }

        [JsonProperty("sejamcode_verified")]
        public bool? SejamCodeVerified { get; set; }

        [JsonProperty("physical_verified")]
        public bool? PhysicalVerified { get; set; }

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

        [JsonProperty("foreigncode_verifiers")]
        public List<object> ForeignCodeVerifiers { get; set; }

        [JsonProperty("physical_verifiers")]
        public List<object> PhysicalVerifiers { get; set; }

        [JsonProperty("exchangecode_verifiers")]
        public List<object> ExchangeCodeVerifiers { get; set; }

        [JsonProperty("sejamcode_verifiers")]
        public List<object> SejamCodeVerifiers { get; set; }

        [JsonProperty("updated_at")]
        public long? UpdatedAt { get; set; }

        [JsonProperty("legalInfo")]
        public ResponseLegalInfo LegalInfo { get; set; }

        [JsonProperty("socialInfoList")]
        public List<ResponseSocialInfo> SocialInfoList { get; set; }

        [JsonProperty("scope")]
        public string Scope { get; set; }

        [JsonProperty("birthdate")]
        public string BirthDate { get; set; }

        [JsonProperty("zoneinfo")]
        public string ZoneInfo { get; set; }

        [JsonProperty("thingInfo")]
        public ResponseThingInfo ThingInfo { get; set; }

        [JsonProperty("legalInquireStatus")]
        public List<ResponseLegalInquireStatus> LegalInquireStatus { get; set; }

        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("client_metadata")]
        public string ClientMetadata { get; set; }

        [JsonProperty("signatureImage")]
        public string SignatureImage { get; set; }

        [JsonProperty("picture")]
        public string Picture { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }
    }
}
