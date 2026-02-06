using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.Tashilat.AddAutoReceiveInstallment.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.Tashilat.AddAutoReceiveInstallment.Builders.RequestModelBuilder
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
                FileNumber = RandomGenerator.StringMaker.Get(),
                DepositNumbers = RandomGenerator.ListMaker.GetString(2),
                
            };
        }
    }
}
