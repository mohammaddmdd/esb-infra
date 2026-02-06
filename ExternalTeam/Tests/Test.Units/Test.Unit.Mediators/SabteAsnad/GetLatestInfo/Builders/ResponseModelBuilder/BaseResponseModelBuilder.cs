using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResponseModels;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.SubModels;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public ResponseTest ValidModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private ResponseTest BuildValidModel()
        {
            return new ResponseTest
            {
                Result = new ResponseResultTest
                { 
                    Successful = true,
                    Message= RandomGenerator.StringMaker.Get(),
                    No= RandomGenerator.StringMaker.Get(),
                    Description=RandomGenerator.StringMaker.Get(),
                    Code="1000",
                },
                TheCCompany= new TheCCompanyResponseTest
                {
                    CreateDateTime=RandomGenerator.StringMaker.Get(),
                    ActivityDate=RandomGenerator.StringMaker.Get(),
                    AddressDesc=RandomGenerator.StringMaker.Get(),
                    EmailAddress=RandomGenerator.StringMaker.Get(),
                    FaxNumber=RandomGenerator.StringMaker.Get(),
                    FixPhoneNumber=RandomGenerator.StringMaker.Get(),
                    IssuanceDate=RandomGenerator.StringMaker.Get(),
                    Name=RandomGenerator.StringMaker.Get(),
                    NationalCode=RandomGenerator.StringMaker.Get(),
                    PostCode=RandomGenerator.StringMaker.Get(),
                    RegisterDate=RandomGenerator.StringMaker.Get(),
                    RegisterNumber=RandomGenerator.StringMaker.Get(),
                    SmsNumber=RandomGenerator.StringMaker.Get(),
                    WebAddress=RandomGenerator.StringMaker.Get(),
                    TheNajaUnit=new NAJAUnitResponseTest
                    { 
                        Code= RandomGenerator.StringMaker.Get(),
                        State= RandomGenerator.StringMaker.Get(),
                        UnitName= RandomGenerator.StringMaker.Get(),
                    },
                    TheCICompanyType= new CICompanyTypeResponseTest
                    { 
                        Code= RandomGenerator.StringMaker.Get(),
                        State= RandomGenerator.StringMaker.Get(),
                        Title= RandomGenerator.StringMaker.Get(),
                    },
                    TheGeoLocation=new GeoLocationResponseTest
                    { 
                        State= RandomGenerator.StringMaker.Get(),
                        LocationCode= RandomGenerator.StringMaker.Get(),
                        LocationName= RandomGenerator.StringMaker.Get(),
                        LocationType= RandomGenerator.StringMaker.Get(),
                    },
                    TheObjectState=new ObjectStateResponseTest
                    { 
                        Code= RandomGenerator.StringMaker.Get(),
                        StateType = RandomGenerator.StringMaker.Get(),
                        Title=RandomGenerator.StringMaker.Get(),
                    },
                    TheUnit=new UnitResponseTest
                    { 
                        Code= RandomGenerator.StringMaker.Get(),
                        State= RandomGenerator.StringMaker.Get(),
                        UnitName= RandomGenerator.StringMaker.Get(),
                    }
                }
            };
        }
    }
}
