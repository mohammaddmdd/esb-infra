using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels
{
    public class ResponseLegalInfo
    {
        [JsonProperty("fatherName")]
        public string FatherName { get; set; }

        [JsonProperty("identificationNumber")]
        public string IdentificationNumber { get; set; }

        [JsonProperty("deathStatus")]
        public string DeathStatus { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        [JsonProperty("deathDate")]
        public string DeathDate { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("identifierSerial")]
        public string IdentifierSerial { get; set; }

        [JsonProperty("identifierSeri")]
        public string IdentifierSeri { get; set; }

        [JsonProperty("postalCode")]
        public long? PostalCode { get; set; }

        [JsonProperty("postalCodeDescription")]
        public string PostalCodeDescription { get; set; }

        [JsonProperty("bookNo")]
        public long? BookNo { get; set; }

        [JsonProperty("bookRow")]
        public long? BookRow { get; set; }

        [JsonProperty("officeCode")]
        public long? OfficeCode { get; set; }

        [JsonProperty("officeName")]
        public string OfficeName { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("nationalCardSerial")]
        public string NationalCardSerial { get; set; }

        [JsonProperty("birthState")]
        public string BirthState { get; set; }
    }
}