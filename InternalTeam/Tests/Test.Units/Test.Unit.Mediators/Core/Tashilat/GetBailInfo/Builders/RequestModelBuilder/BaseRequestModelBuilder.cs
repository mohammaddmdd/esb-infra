using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.Tashilat.GetBailInfo.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.GetBailInfo.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest ValidModelWithNationalCode { get; }
        public static InputRequestModelTest ValidModelWithCentralBankCode { get; }

        static BaseRequestModelBuilder()
        {
            ValidModelWithNationalCode = BuildValidModelWithNationalCode();
            ValidModelWithCentralBankCode = BuildValidModelCentralBankCode();
        }

        public static TheoryData<InputTest> SuccessModelWithNationalCode
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModelWithNationalCode.ToJson()),
                   
                };

                return theoryData;
            }
        }
        public static TheoryData<InputTest> SuccessModelWithCentralBankCode
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModelWithCentralBankCode.ToJson())
                };

                return theoryData;
            }
        }
        private static InputRequestModelTest BuildValidModelCentralBankCode()
        {
            return new InputRequestModelTest()
            {
                CentralBankCode = RandomGenerator.StringMaker.Get(),
            };
        } private static InputRequestModelTest BuildValidModelWithNationalCode()
        {
            return new InputRequestModelTest()
            {
                NationalCode = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
