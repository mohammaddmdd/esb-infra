using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletCreateForBankCustomer.Builders.RequestModelBuilder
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
                ProductID = RandomGenerator.StringMaker.GetNumeric(4),
                NationalCode = RandomGenerator.StringMaker.GetNumeric(10),  
                MobileNo= "09121234567"
            };
        }
    }
}
