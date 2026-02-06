using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels
{
    public class ResponseBusinessInfo
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("guilds")]
        public List<ResponseGuild> Guilds { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("coverImage")]
        public string CoverImage { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("cellphone")]
        public string Cellphone { get; set; }

        [JsonProperty("postalcode")]
        public string Postalcode { get; set; }

        [JsonProperty("latitude")]
        public decimal? Latitude { get; set; }

        [JsonProperty("longitude")]
        public decimal? Longitude { get; set; }

        //[JsonProperty("subscriptionCount")]
        //public long? SubscriptionCount { get; set; }

        //[JsonProperty("subscribed")]
        //public bool? Subscribed { get; set; }

        [JsonProperty("numOfComments")]
        public long? NumberOfComments { get; set; }

        //[JsonProperty("rate")]
        //public ResponseRate Rate { get; set; }

        [JsonProperty("userId")]
        public string UserId { get; set; }

        [JsonProperty("ssoId")]
        public long? SsoId { get; set; }

        [JsonProperty("numOfProducts")]
        public long? NumberOfProducts { get; set; }

        [JsonProperty("sheba")]
        public string Sheba { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("fullAddress")]
        public string FullAddress { get; set; }

        //[JsonProperty("tags")]
        //public List<string> Tags { get; set; }

        //[JsonProperty("tagTrees")]
        //public List<string> TagTrees { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("agent")]
        public ResponseAgent Agent { get; set; }

        [JsonProperty("numOfLike")]
        public long? NumberOfLike { get; set; }

        [JsonProperty("numOfDislike")]
        public long? NumberOfDislike { get; set; }

        [JsonProperty("legalInfo")]
        public ResponseLegalInfo LegalInfo { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("creator")]
        public ResponseBaseUser Creator { get; set; }

        [JsonProperty("owner")]
        public ResponseOwner Owner { get; set; }

        [JsonProperty("hasBranch")]
        public bool? HasBranch { get; set; }

        [JsonProperty("businessType")]
        public string BusinessType { get; set; }

        [JsonProperty("registeredInSayyah")]
        public bool? RegisteredInSayyah { get; set; }

        [JsonProperty("addressId")]
        public long? AddressId { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("activationDate")]
        public long? ActivationDate { get; set; }

        [JsonProperty("faxNumber")]
        public string FaxNumber { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("economicCode")]
        public string EconomicCode { get; set; }

        [JsonProperty("businessRequestConfirmationSrvs")]
        public List<ResponseRequestConfirmation> BusinessRequestConfirmationServer { get; set; }
    }
}
