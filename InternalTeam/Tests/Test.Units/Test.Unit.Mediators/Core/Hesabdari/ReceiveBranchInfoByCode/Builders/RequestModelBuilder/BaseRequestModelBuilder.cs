using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Core.Hesabdari.ReceiveBranchInfoByCode.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Hesabdari.ReceiveBranchInfoByCode.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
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
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }
        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest()
            {
                BranchCode = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
