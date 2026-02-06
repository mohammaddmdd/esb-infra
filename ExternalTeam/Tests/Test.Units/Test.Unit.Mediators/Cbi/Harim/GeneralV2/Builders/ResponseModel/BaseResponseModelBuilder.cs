using ServiceBus.ApiGateway.Core.Business.Helper;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Harim.GeneralV2.Shares;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Harim.GeneralV2.Builders.ResponseModel
{
    public partial class BaseResponseModelBuilder
    {
        public InputTest SuccessModel
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }
        private static string BuildValidModel()
        {
            return $@"<com.fanap.cms.service.valueobjects.OTPGenerationResultVO>
                         <rsCode>{HarimConst.Success}</rsCode>
                         <inputData>{InputDataType.General}</inputData>
                         <message>عمليات با موفقيت انجام شد</message>
                         <coreRSCode></coreRSCode>
                         <mobileNumber>{Faker.Phone.Number()}</mobileNumber>
                         <dataValidUntilTimestamp>{new PersianDateTimeHelper(RandomGenerator.DateTimeMaker.GetMiladi()).ToString("yyyy/MM/dd-HH:MM:ss")}</dataValidUntilTimestamp>
                         <code>{RandomGenerator.StringMaker.GetNumeric(5)}</code>
                    </com.fanap.cms.service.valueobjects.OTPGenerationResultVO>";
        }
    }
}
