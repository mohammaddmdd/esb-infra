using Newtonsoft.Json;
namespace Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Models.ResponseModels
{
    public class ResponseCustomerProfile
    {
        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("email_unverified")]
        public string EmailUnverified { get; set; }

        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("nationalCode_verified")]
        public string NationalCodeVerified { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("profileImage")]
        public string ProfileImage { get; set; }

        [JsonProperty("cellphoneNumber")]
        public string CellphoneNumber { get; set; }

        [JsonProperty("cellphoneNumber_unverified")]
        public string CellphoneNumberUnverified { get; set; }

        [JsonProperty("userId")]
        public long? UserId { get; set; }

        [JsonProperty("sheba")]
        public string Sheba { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("ssoId")]
        public string SsoId { get; set; }

        [JsonProperty("ssoIssuerCode")]
        public long? SsoIssuerCode { get; set; }

        [JsonProperty("client_metadata")]
        public string ClientMetadata { get; set; }

        [JsonProperty("financialLevelSrv")]
        public ResponseFinancialLevelSrv FinancialLevelSrv { get; set; }

        [JsonProperty("pasargadCustomerNumber")]
        public string PasargadCustomerNumber { get; set; }

        [JsonProperty("customerGroupType")]
        public string CustomerGroupType { get; set; }

        [JsonProperty("shahabCode")]
        public string ShahabCode { get; set; }

        [JsonProperty("registeredInSayyah")]
        public bool? RegisteredInSayyah { get; set; }
    }
}
