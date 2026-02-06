using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels
{
    public class ResponseCustomerProfile
    {
        [JsonProperty("pasargadCustomerNumber")]
        public string PasargadCustomerNumber { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        #region Properties With JsonIgnore

        [JsonIgnore]
        [JsonProperty("shahabCode")]
        public string ShahabCode { get; set; }

        [JsonIgnore]
        [JsonProperty("registeredInSayyah")]
        public bool? RegisteredInSayyah { get; set; }

        [JsonIgnore]
        [JsonProperty("jobs")]
        public List<ResponseJob> Jobs { get; set; }

        [JsonIgnore]
        [JsonProperty("readOnlyFields")]
        public string ReadOnlyFields { get; set; }

        [JsonIgnore]
        [JsonProperty("financialLevelSrv")]
        public ResponseFinancialLevel FinancialLevelSrv { get; set; }

        [JsonIgnore]
        [JsonProperty("legalInfo")]
        public ResponseLegalInfo LegalInfo { get; set; }

        [JsonIgnore]
        [JsonProperty("ssoIssuerCode")]
        public long? SsoIssuerCode { get; set; }

        [JsonIgnore]
        [JsonProperty("ssoId")]
        public string SsoId { get; set; }

        [JsonIgnore]
        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonIgnore]
        [JsonProperty("chatReceiveEnable")]
        public bool? ChatReceiveEnable { get; set; }

        [JsonIgnore]
        [JsonProperty("chatSendEnable")]
        public bool? ChatSendEnable { get; set; }

        [JsonIgnore]
        [JsonProperty("guest")]
        public bool? Guest { get; set; }

        [JsonIgnore]
        [JsonProperty("userId")]
        public long? UserId { get; set; }

        [JsonIgnore]
        [JsonProperty("cellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [JsonIgnore]
        [JsonProperty("joinDate")]
        public long? JoinDate { get; set; }

        [JsonIgnore]
        [JsonProperty("profileImage")]
        public string ProfileImage { get; set; }

        [JsonIgnore]
        [JsonProperty("followingCount")]
        public long? FollowingCount { get; set; }

        [JsonIgnore]
        [JsonProperty("birthDate")]
        public long? BirthDate { get; set; }

        [JsonIgnore]
        [JsonProperty("nickName")]
        public string NickName { get; set; }

        [JsonIgnore]
        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonIgnore]
        [JsonProperty("nationalCode_verified")]
        public string NationalCodeVerified { get; set; }

        [JsonIgnore]
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonIgnore]
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonIgnore]
        [JsonProperty("version")]
        public long? Version { get; set; }

        [JsonIgnore]
        [JsonProperty("sheba")]
        public string Sheba { get; set; }

        [JsonIgnore]
        [JsonProperty("addressSrv")]
        public ResponseAddress AddressSrv { get; set; }

        [JsonIgnore]
        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonIgnore]
        [JsonProperty("email_unverified")]
        public string EmailUnverified { get; set; }

        [JsonIgnore]
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonIgnore]
        [JsonProperty("score")]
        public long? Score { get; set; }

        [JsonIgnore]
        [JsonProperty("imageInfo")]
        public ResponseCustomerProfileImageInfo ImageInfo { get; set; }

        [JsonIgnore]
        [JsonProperty("cellphoneNumber_unverified")]
        public string CellphoneNumberUnverified { get; set; }

        [JsonIgnore]
        [JsonProperty("client_metadata")]
        public string ClientMetadata { get; set; }

        [JsonIgnore]
        [JsonProperty("religion")]
        public string Religion { get; set; }

        [JsonIgnore]
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonIgnore]
        [JsonProperty("education")]
        public string Education { get; set; }

        [JsonIgnore]
        [JsonProperty("birthCountry")]
        public string BirthCountry { get; set; }

        [JsonIgnore]
        [JsonProperty("registerCityLocation")]
        public string RegisterCityLocation { get; set; }

        [JsonIgnore]
        [JsonProperty("registerStateLocation")]
        public string RegisterStateLocation { get; set; }

        [JsonIgnore]
        [JsonProperty("nationalityCountry")]
        public string NationalityCountry { get; set; }

        [JsonIgnore]
        [JsonProperty("surname")]
        public string Surname { get; set; }

        [JsonIgnore]
        [JsonProperty("maritalStatus")]
        public string MaritalStatus { get; set; }

        [JsonIgnore]
        [JsonProperty("serialType")]
        public string SerialType { get; set; }

        [JsonIgnore]
        [JsonProperty("registerZoneNumber")]
        public string RegisterZoneNumber { get; set; }

        [JsonIgnore]
        [JsonProperty("residentialStatus")]
        public string ResidentialStatus { get; set; }

        [JsonIgnore]
        [JsonProperty("customerGroupType")]
        public string CustomerGroupType { get; set; }

        [JsonIgnore]
        [JsonProperty("thingProfile")]
        public ResponseThingProfile ThingProfile { get; set; }

        [JsonIgnore]
        [JsonProperty("follower")]
        public bool? Follower { get; set; }

        #endregion
    }
}