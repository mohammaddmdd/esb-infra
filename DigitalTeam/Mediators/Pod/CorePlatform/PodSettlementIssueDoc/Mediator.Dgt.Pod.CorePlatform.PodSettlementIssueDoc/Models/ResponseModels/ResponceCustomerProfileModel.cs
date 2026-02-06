using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResponseModels
{
    public class ResponceCustomerProfile
    {
        [JsonProperty("version")]
        public long? Version { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("nationalCode_verified")]
        public string NationalCodeVerified { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("addressSrv")]
        public ResponseAddress AddressServer { get; set; }

        [JsonProperty("nickName")]
        public string NickName { get; set; }

        [JsonProperty("birthDate")]
        public long? BirthDate { get; set; }

        [JsonProperty("followingCount")]
        public long? FollowingCount { get; set; }


        [JsonProperty("joinDate")]
        public long? JoinDate { get; set; }

        [JsonProperty("cellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [JsonProperty("userId")]
        public long? UserId { get; set; }

        [JsonProperty("sheba")]
        public string Sheba { get; set; }

        [JsonProperty("guest")]
        public bool? Guest { get; set; }

        [JsonProperty("chatSendEnable")]
        public bool? ChatSendEnable { get; set; }


        [JsonProperty("chatReceiveEnable")]
        public bool? ChatReceiveEnable { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("ssoId")]
        public string SsoId { get; set; }

        [JsonProperty("ssoIssuerCode")]
        public long? SsoIssuerCode { get; set; }

        [JsonProperty("legalInfo")]
        public ResponseLegalInfo LegalInfo { get; set; }

        [JsonProperty("financialLevelSrv")]
        public ResponseFinancialLevel FinancialLevelServer { get; set; }

        [JsonProperty("readOnlyFields")]
        public string ReadOnlyFields { get; set; }

        [JsonProperty("pasargadCustomerNumber")]
        public string PasargadCustomerNumber { get; set; }

        [JsonProperty("shahabCode")]
        public string ShahabCode { get; set; }

        [JsonProperty("master")]
        public bool? Master { get; set; }

        [JsonProperty("registeredInSayyah")]
        public bool? RegisteredInSayyah { get; set; }

    }
}
