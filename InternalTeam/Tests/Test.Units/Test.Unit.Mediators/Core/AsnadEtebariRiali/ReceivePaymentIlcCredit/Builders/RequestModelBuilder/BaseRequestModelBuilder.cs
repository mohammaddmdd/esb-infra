using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.ReceivePaymentIlcCredit.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.ReceivePaymentIlcCredit.Builders.RequestModelBuilder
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
                PaymentComment = RandomGenerator.StringMaker.Get(),
                PaymentAmount = RandomGenerator.StringMaker.GetNumeric(10),
                CustomerDepositNumber = RandomGenerator.StringMaker.Get(),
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