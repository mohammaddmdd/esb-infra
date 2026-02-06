using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.Sepordeh.MakeCommercialDeposit.Models;

namespace Test.Unit.Mediators.Core.Sepordeh.MakeCommercialDeposit.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                DepositNumberOrIban = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
