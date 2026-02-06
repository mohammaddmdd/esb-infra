using Newtonsoft.Json;

namespace Mediator.Ex.SabtAsnad.GetLatestInfo.Models.SubModels
{
    public class TheCCompanyOutputRequest
    {
        public string NationalCode { get; set; }

        internal static TheCCompanyOutputRequest Set(string nationalCode)
        {
            if (string.IsNullOrEmpty(nationalCode)) return null;

            return new TheCCompanyOutputRequest()
            {
                NationalCode = nationalCode,
            };
        }
    }

    public class TheCCompanyResponse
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

        [JsonProperty("FiXPHONENUMBER")]
        public string FixPhoneNumber { get; set; }

        [JsonProperty("FAXNUMBER")]
        public string FaxNumber { get; set; }

        [JsonProperty("EMAILADDRESS")]
        public string EmailAddress { get; set; }

        [JsonProperty("ADDRESSDESC")]
        public string AddressDesc { get; set; }

        [JsonProperty("SMSNUMBER")]
        public string SmsNumber { get; set; }

        [JsonProperty("ACTIVITYENDDATE")]
        public string ActivityDate { get; set; }

        [JsonProperty("TheNAJAUnit")]
        public NAJAUnitResponse TheNajaUnit { get; set; }
        [JsonProperty("TheCICompanyType")]
        public CICompanyTypeResponse TheCICompanyType { get; set; }

        [JsonProperty("TheGeoLocation")]
        public GeoLocationResponse TheGeoLocation { get; set; }

        [JsonProperty("TheObjectState")]
        public ObjectStateResponse TheObjectState { get; set; }

        [JsonProperty("TheUnit")]
        public UnitResponse TheUnit { get; set; }
    }
}
