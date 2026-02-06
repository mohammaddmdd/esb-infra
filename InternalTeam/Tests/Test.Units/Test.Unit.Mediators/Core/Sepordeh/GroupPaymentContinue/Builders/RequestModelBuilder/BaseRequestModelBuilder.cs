using Test.Unit.Mediators.Core.Sepordeh.GroupPaymentContinue.Models;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.BTM.Helpers;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentContinue.Builders.RequestModelBuilder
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
                FileName =RandomGenerator.StringMaker.Get()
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
