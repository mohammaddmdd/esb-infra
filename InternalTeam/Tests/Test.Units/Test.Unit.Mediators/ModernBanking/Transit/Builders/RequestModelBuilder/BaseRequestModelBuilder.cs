using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.ModernBanking.Transit.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.Transit.Builders.RequestModelBuilder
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
                InstanceId = RandomGenerator.IntegerMaker.Get(),
                TransitionName = RandomGenerator.StringMaker.Get(),
                RowVersion = RandomGenerator.StringMaker.Get(),
                Data = new Data { IsSigned = RandomGenerator.BoolMaker.Get()}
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