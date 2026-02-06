using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResponseModels
{
    public class ResponseCustomerProfile
    {
        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("pasargadCustomerNumber")]
        public string PasargadCustomerNumber { get; set; }

        [JsonProperty("registeredInSayyah")]
        public bool? RegisteredInSayyah { get; set; }

        [JsonProperty("shahabCode")]
        public string ShahabCode { get; set; }

        [JsonProperty("jobs")]
        public List<ResponseJob> Jobs { get; set; }

        [JsonProperty("readOnlyFields")]
        public string ReadOnlyFields { get; set; }

        [JsonProperty("financialLevelSrv")]
        public ResponseFinancialLevel FinancialLevelSrv { get; set; }

        [JsonProperty("legalInfo")]
        public ResponseLegalInfo LegalInfo { get; set; }

        [JsonProperty("ssoIssuerCode")]
        public long? SsoIssuerCode { get; set; }

        [JsonProperty("ssoId")]
        public string SsoId { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("chatReceiveEnable")]
        public bool? ChatReceiveEnable { get; set; }

        [JsonProperty("chatSendEnable")]
        public bool? ChatSendEnable { get; set; }

        [JsonProperty("guest")]
        public bool? Guest { get; set; }

        [JsonProperty("userId")]
        public long? UserId { get; set; }

        [JsonProperty("cellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [JsonProperty("joinDate")]
        public long? JoinDate { get; set; }

        [JsonProperty("profileImage")]
        public string ProfileImage { get; set; }

        [JsonProperty("followingCount")]
        public long? FollowingCount { get; set; }

        [JsonProperty("birthDate")]
        public long? BirthDate { get; set; }

        [JsonProperty("nickName")]
        public string NickName { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("nationalCode_verified")]
        public string NationalCodeVerified { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("version")]
        public long? Version { get; set; }

        [JsonProperty("sheba")]
        public string Sheba { get; set; }

        [JsonProperty("addressSrv")]
        public ResponseAddress AddressSrv { get; set; }

        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("email_unverified")]
        public string EmailUnverified { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("score")]
        public long? Score { get; set; }

        [JsonProperty("imageInfo")]
        public ResponseCustomerProfileImageInfo ImageInfo { get; set; }

        [JsonProperty("cellphoneNumber_unverified")]
        public string CellphoneNumberUnverified { get; set; }

        [JsonProperty("client_metadata")]
        public string ClientMetadata { get; set; }

        [JsonProperty("religion")]
        public string Religion { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("education")]
        public string Education { get; set; }

        [JsonProperty("birthCountry")]
        public string BirthCountry { get; set; }

        [JsonProperty("registerCityLocation")]
        public string RegisterCityLocation { get; set; }

        [JsonProperty("registerStateLocation")]
        public string RegisterStateLocation { get; set; }

        [JsonProperty("nationalityCountry")]
        public string NationalityCountry { get; set; }

        [JsonProperty("surname")]
        public string Surname { get; set; }

        [JsonProperty("maritalStatus")]
        public string MaritalStatus { get; set; }

        [JsonProperty("serialType")]
        public string SerialType { get; set; }

        [JsonProperty("registerZoneNumber")]
        public string RegisterZoneNumber { get; set; }

        [JsonProperty("residentialStatus")]
        public string ResidentialStatus { get; set; }

        [JsonProperty("customerGroupType")]
        public string CustomerGroupType { get; set; }

        [JsonProperty("thingProfile")]
        public ResponseThingProfile ThingProfile { get; set; }

        [JsonProperty("follower")]
        public bool? Follower { get; set; }
    }
}