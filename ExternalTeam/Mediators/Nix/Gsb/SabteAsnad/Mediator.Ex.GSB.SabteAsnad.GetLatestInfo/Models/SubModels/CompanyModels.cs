using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class CompanyResponse
    {
        [JsonProperty("CreateDateTime")]
        public string CreateDateTime { get; set; }

        [JsonProperty("WEBADDRESS")]
        public string WebAddress { get; set; }

        [JsonProperty("REGISTERNUMBER")]
        public string RegisterNumber { get; set; }

        [JsonProperty("REGISTERDATE")]
        public string RegisterDate { get; set; }

        [JsonProperty("POSTCODE")]
        public string PostCode { get; set; }

        [JsonProperty("NATIONALCODE")]
        public string NationalCode { get; set; }

        [JsonProperty("NAME")]
        public string Name { get; set; }

        [JsonProperty("ISSUANCEDATE")]
        public string IssuanceDate { get; set; }

        [JsonProperty("FIXPHONENUMBER")]
        public string FixPhoneNumber { get; set; }

        [JsonProperty("FAXNUMBER")]
        public string FaxNumber { get; set; }

        [JsonProperty("EMAILADDRESS")]
        public string EmailAddress { get; set; }

        [JsonProperty("ADDRESSDESC")]
        public string AddressDescription { get; set; }

        [JsonProperty("SMSNUMBER")]
        public string SmsNumber { get; set; }

        [JsonProperty("ACTIVITYENDDATE")]
        public string ActivityEndDate { get; set; }

        [JsonProperty("TheNAJAUnit")]
        public NajaUnitResponse NajaUnit { get; set; }

        [JsonProperty("TheCICompanyType")]
        public CompanyTypeResponse CompanyType { get; set; }

        [JsonProperty("TheGeoLocation")]
        public GeoLocationResponse GeoLocation { get; set; }

        [JsonProperty("TheObjectState")]
        public ObjectStateResponse ObjectState { get; set; }

        [JsonProperty("TheUnit")]
        public UnitResponse Unit { get; set; }        
    }
}
