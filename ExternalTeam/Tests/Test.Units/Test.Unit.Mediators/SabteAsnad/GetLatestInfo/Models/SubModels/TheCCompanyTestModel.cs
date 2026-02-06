using Newtonsoft.Json;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class TheCCompanyOutputRequestTest
    {
        public string NationalCode { get; set; }

        internal static TheCCompanyOutputRequestTest Set(string nationalCode)
        {
            if (string.IsNullOrEmpty(nationalCode)) return null;

            return new TheCCompanyOutputRequestTest()
            {
                NationalCode = nationalCode,
            };
        }
    }

    public class TheCCompanyResponseTest
    {
        public string CreateDateTime { get; set; }
        public string WebAddress { get; set; }
        public string RegisterNumber { get; set; }
        public string RegisterDate { get; set; }
        public string PostCode { get; set; }
        public string NationalCode { get; set; }
        public string Name { get; set; }
        public string IssuanceDate { get; set; }
        public string FixPhoneNumber { get; set; }
        public string FaxNumber { get; set; }
        public string EmailAddress { get; set; }
        public string AddressDesc { get; set; }
        public string SmsNumber { get; set; }

        [JsonProperty("ACTIVITYENDDATE")]
        public string ActivityDate { get; set; }
        public NAJAUnitResponseTest TheNajaUnit { get; set; }
        public CICompanyTypeResponseTest TheCICompanyType { get; set; }
        public GeoLocationResponseTest TheGeoLocation { get; set; }
        public ObjectStateResponseTest TheObjectState { get; set; }
        public UnitResponseTest TheUnit { get; set; }
    }
}
