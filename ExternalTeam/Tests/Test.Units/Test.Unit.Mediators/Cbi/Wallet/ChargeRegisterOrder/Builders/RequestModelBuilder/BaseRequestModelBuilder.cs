using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Wallet.ChargeRegisterOrder.Models;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeRegisterOrder.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static InputRequestTest ValidModel { get; }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                HostKey = "1040",
                Amount = RandomGenerator.IntegerMaker.Get(0, 900000000),
                RequestNo = RandomGenerator.StringMaker.Get(17),
                PersonalWalletAccountNo = RandomGenerator.StringMaker.Get(29),
                DepositeNo = RandomGenerator.StringMaker.Get(29),
                Description = RandomGenerator.StringMaker.Get(50),
                NationalCode = RandomGenerator.StringMaker.GetNumeric(10)
            };
        }
    }
}
