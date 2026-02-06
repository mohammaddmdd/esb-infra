using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.Sepordeh.CheckCommercialDeposit.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.CheckCommercialDeposit.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTestModel ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static InputRequestTestModel BuildValidModel()
        {
            return new InputRequestTestModel
            {
                DepositNumberOrIban = RandomGenerator.StringMaker.Get()
            };
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }
    }
}
