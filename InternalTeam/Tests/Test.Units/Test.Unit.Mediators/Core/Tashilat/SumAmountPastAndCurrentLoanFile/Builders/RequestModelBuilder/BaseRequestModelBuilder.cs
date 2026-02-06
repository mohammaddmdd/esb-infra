using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.Tashilat.SumAmountPastAndCurrentLoanFile.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Tashilat.SumAmountPastAndCurrentLoanFile.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static RequestModelTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static InputTest SuccessModel
        {
            get
            {
                return InputTest.Set(
                        rsCode: new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        requestBody: ValidModel.ToJson(),
                        extraData: null);
            }
        }

        private static RequestModelTest BuildValidModel()
        {
            return new RequestModelTest
            {
                CustomerNumber = RandomGenerator.StringMaker.GetNumeric(5),
            };
        }
    }
}
