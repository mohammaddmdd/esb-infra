using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.PayaSatna.DirectDebits.CancelDDCO.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.DirectDebits.CancelDDCO.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };
            }
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest
            {
                EndToEndId = RandomGenerator.StringMaker.Get(),
                CancelReason = RandomGenerator.StringMaker.Get(),
                CancelReasonDescription = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
