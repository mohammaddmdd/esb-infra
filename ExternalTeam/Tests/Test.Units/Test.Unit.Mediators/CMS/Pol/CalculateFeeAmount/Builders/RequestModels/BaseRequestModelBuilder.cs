using Test.Unit.Mediators.CMS.Pol.CalculateFeeAmount.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.CMS.Pol.CalculateFeeAmount.Builders.RequestModels
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static BaseRequestModelBuilder() => ValidModel = BuildValidModel();

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                return new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                Amount = RandomGenerator.DoubleMaker.Get(),
                CustomerNumber = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
