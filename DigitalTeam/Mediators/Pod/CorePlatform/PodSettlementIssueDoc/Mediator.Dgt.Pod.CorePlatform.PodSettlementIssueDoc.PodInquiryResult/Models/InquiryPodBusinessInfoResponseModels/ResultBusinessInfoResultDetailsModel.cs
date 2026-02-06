using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.PodInquiryResult.Models.InquiryPodBusinessInfoResponseModels
{
    public class ResultBusinessInfoResultDetails
    {
        [JsonProperty("Id")]
        public long? Id { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("Guilds")]
        public List<Object> Guilds { get; set; }

        [JsonProperty("Description")]
        public string Description { get; set; }

        [JsonProperty("Address")]
        public string Address { get; set; }

        [JsonProperty("City")]
        public string City { get; set; }

        [JsonProperty("State")]
        public string State { get; set; }

        [JsonProperty("Country")]
        public string Country { get; set; }

        [JsonProperty("Postalcode")]
        public string Postalcode { get; set; }

        [JsonProperty("Latitude")]
        public decimal? Latitude { get; set; }

        [JsonProperty("Longitude")]
        public decimal? Longitude { get; set; }

        [JsonProperty("UserId")]
        public string UserId { get; set; }

        [JsonProperty("SsoId")]
        public long? SsoId { get; set; }

        [JsonProperty("FullAddress")]
        public string FullAddress { get; set; }

        [JsonProperty("Active")]
        public bool? Active { get; set; }

        [JsonProperty("LegalInfo")]
        public string LegalInfo { get; set; }

        [JsonProperty("Username")]
        public string Username { get; set; }

        [JsonProperty("Owner")]
        public object Owner { get; set; }

        [JsonProperty("HasBranch ")]
        public bool? hasBranch { get; set; }

        [JsonProperty("BusinessType")]
        public string BusinessType { get; set; }

        [JsonProperty("RegisteredInSayyah")]
        public bool? RegisteredInSayyah { get; set; }

        [JsonProperty("AddressId")]
        public long? AddressId { get; set; }

        [JsonProperty("CreationDate")]
        public string CreationDate { get; set; }

        [JsonProperty("ActivationDate")]
        public string ActivationDate { get; set; }

        [JsonProperty("Image")]
        public string Image { get; set; }

        [JsonProperty("CoverImage")]
        public string CoverImage { get; set; }

        [JsonProperty("Phone")]
        public string Phone { get; set; }

        [JsonProperty("Cellphone")]
        public string Cellphone { get; set; }

        [JsonProperty("NumberOfComments")]
        public long? NumberOfComments { get; set; }

        [JsonProperty("NumberOfProducts")]
        public long? NumberOfProducts { get; set; }

        [JsonProperty("Iban")]
        public string Iban { get; set; }

        [JsonProperty("Email")]
        public string Email { get; set; }

        [JsonProperty("Link")]
        public string Link { get; set; }

        [JsonProperty("NumberOfLike")]
        public long? NumberOfLike { get; set; }

        [JsonProperty("NumberOfDislike")]
        public long? NumberOfDislike { get; set; }

        [JsonProperty("FaxNumber")]
        public string FaxNumber { get; set; }

        [JsonProperty("FirstName")]
        public string FirstName { get; set; }

        [JsonProperty("LastName")]
        public string LastName { get; set; }

        [JsonProperty("NationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("EconomicCode")]
        public string EconomicCode { get; set; }


    }
}
