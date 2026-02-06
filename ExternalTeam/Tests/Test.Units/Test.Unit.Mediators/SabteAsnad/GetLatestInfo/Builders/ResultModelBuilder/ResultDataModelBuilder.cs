using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResponseModels;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.SubModels;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResultDataModels;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultDataTest CreateSuccess(ResponseTest response)
        {
            return new ResultDataTest
            {
                CreateDateTime = response.TheCCompany.CreateDateTime,
                ActivityDate =response.TheCCompany.ActivityDate,
                AddressDesc=response.TheCCompany.AddressDesc,
                EmailAddress=response.TheCCompany.EmailAddress,
                FaxNumber=response.TheCCompany.FaxNumber,
                FixPhoneNumber=response.TheCCompany.FixPhoneNumber,
                IssuanceDate=response.TheCCompany.IssuanceDate,
                Name=response.TheCCompany.Name,
                NationalCode=response.TheCCompany.NationalCode,
                PostCode=response.TheCCompany.PostCode,
                RegisterDate=response.TheCCompany.RegisterDate,
                RegisterNumber=response.TheCCompany.RegisterNumber,
                SmsNumber=response.TheCCompany.SmsNumber,
                WebAddress=response.TheCCompany.WebAddress,
                TheNajaUnit = new NAJAUnitResultTest
                {
                    Code = response.TheCCompany.TheNajaUnit.Code,
                    State = response.TheCCompany.TheNajaUnit.State ,
                    UnitName = response.TheCCompany.TheNajaUnit.UnitName ,
                },
                TheCICompanyType = new CICompanyTypeResultTest
                {
                    Code = response.TheCCompany.TheCICompanyType.Code ,
                    State = response.TheCCompany.TheCICompanyType.State,
                    Title = response.TheCCompany.TheCICompanyType.Title,
                },
                TheGeoLocation = new GeoLocationResultTest
                {
                    State = response.TheCCompany.TheGeoLocation.State,
                    LocationCode = response.TheCCompany.TheGeoLocation.LocationCode,
                    LocationName = response.TheCCompany.TheGeoLocation.LocationName,
                    LocationType = response.TheCCompany.TheGeoLocation.LocationType,
                },
                TheObjectState = new ObjectStateResultTest
                {
                    Code = response.TheCCompany.TheObjectState.Code,
                    StateType = response.TheCCompany.TheObjectState.StateType,
                    Title = response.TheCCompany.TheObjectState.Title,
                },
                TheUnit = new UnitResultTest
                {
                    Code = response.TheCCompany.TheUnit.Code,
                    State = response.TheCCompany.TheUnit.State,
                    UnitName = response.TheCCompany.TheUnit.UnitName,
                }
            };
        }
    }
}
