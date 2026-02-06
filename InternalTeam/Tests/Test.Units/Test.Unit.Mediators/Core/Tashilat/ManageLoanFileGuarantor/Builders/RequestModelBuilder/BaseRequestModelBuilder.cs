using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.Tashilat.ManageLoanFileGuarantor.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.ManageLoanFileGuarantor.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest ValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest
            {
                Guarantor = RandomGenerator.ListMaker.GetString(2),
                GuarantorPercent = RandomGenerator.ListMaker.GetInt(2),
                FileNumber = RandomGenerator.StringMaker.Get()
            };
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
    }
}
