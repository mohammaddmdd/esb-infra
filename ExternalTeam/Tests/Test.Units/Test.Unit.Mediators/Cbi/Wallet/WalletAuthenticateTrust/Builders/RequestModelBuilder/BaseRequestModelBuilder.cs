using Mediator.Ex.Wallet.WalletAuthenticateTrust.Shared;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Models;
using Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Wallet.WalletAuthenticateTrust.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }
        public static InputRequestTest CacheFoundValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            CacheFoundValidModel = BuildCacheFoundValidModel();
        }

        public static TheoryData<InputTest> SuccessTheory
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
        public static TheoryData<InputTest> CacheFoundSuccessTheory
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, CacheFoundValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                HostKey = WalletATTestConst.ValidHostKey,
                MobileNo = RandomGenerator.StringMaker.GetNumeric(20),
                NationalCode = RandomGenerator.StringMaker.GetNumeric(15),
            };
        }

        private static InputRequestTest BuildCacheFoundValidModel()
        {
            return new InputRequestTest
            {
                HostKey = WalletATTestConst.ValidHostKey,
                MobileNo = WalletATTestConst.CacheFoundMobileNumber,
                NationalCode = RandomGenerator.StringMaker.GetNumeric(15),
            };
        }
    }
}
