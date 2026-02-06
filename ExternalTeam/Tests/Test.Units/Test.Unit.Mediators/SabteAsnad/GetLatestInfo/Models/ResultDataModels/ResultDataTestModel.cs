using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResponseModels;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.SubModels;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResultDataModels
{
    public class ResultDataTest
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
        public string ActivityDate { get; set; }
        public NAJAUnitResultTest TheNajaUnit { get; set; }
        public CICompanyTypeResultTest TheCICompanyType { get; set; }
        public GeoLocationResultTest TheGeoLocation { get; set; }
        public ObjectStateResultTest TheObjectState { get; set; }
        public UnitResultTest TheUnit { get; set; }

        public static ResultDataTest Set(ResponseTest response)
        {
            if (response?.TheCCompany == null) return null;

            return new ResultDataTest()
            {
                CreateDateTime = response.TheCCompany.CreateDateTime,
                WebAddress = response.TheCCompany.WebAddress,
                RegisterNumber = response.TheCCompany.RegisterNumber,
                RegisterDate = response.TheCCompany.RegisterDate,
                PostCode = response.TheCCompany.PostCode,
                NationalCode = response.TheCCompany.NationalCode,
                Name = response.TheCCompany.Name,
                IssuanceDate = response.TheCCompany.IssuanceDate,
                FixPhoneNumber = response.TheCCompany.FixPhoneNumber,
                FaxNumber = response.TheCCompany.FaxNumber,
                EmailAddress = response.TheCCompany.EmailAddress,
                AddressDesc = response.TheCCompany.AddressDesc,
                SmsNumber = response.TheCCompany.SmsNumber,
                ActivityDate = response.TheCCompany.ActivityDate,
                TheNajaUnit = NAJAUnitResultTest.Set(response),
                TheCICompanyType = CICompanyTypeResultTest.Set(response),
                TheGeoLocation = GeoLocationResultTest.Set(response),
                TheObjectState = ObjectStateResultTest.Set(response),
                TheUnit = UnitResultTest.Set(response)
            };
        }
    }
}
