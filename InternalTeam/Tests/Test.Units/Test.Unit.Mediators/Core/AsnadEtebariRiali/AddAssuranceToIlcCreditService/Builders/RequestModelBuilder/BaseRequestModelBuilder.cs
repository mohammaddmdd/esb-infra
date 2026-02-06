using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.AddAssuranceToIlcCreditService.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.AddAssuranceToIlcCreditService.Builders.RequestModelBuilder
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
                CreditNumber = RandomGenerator.StringMaker.Get(),
                AssuranceSerial = RandomGenerator.StringMaker.Get(),
                UsedCost = RandomGenerator.StringMaker.GetNumeric(10)
            };
        }

        public static InputTest SuccessModel
        {
            get
            {
                return InputTest.Set(new[] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson());
            }
        }
    }
}
