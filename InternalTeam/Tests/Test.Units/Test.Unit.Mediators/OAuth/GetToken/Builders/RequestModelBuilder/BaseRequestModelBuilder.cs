using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.OAuth.GetToken.Models;

namespace Test.Unit.Mediators.OAuth.GetToken.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTestModel ValidModel { get; }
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
        private static InputRequestTestModel BuildValidModel()
        {
            return new InputRequestTestModel()
            {
                ClientId = RandomGenerator.StringMaker.Get(),
                ClientSecret = RandomGenerator.StringMaker.Get(),
                GrantType = RandomGenerator.StringMaker.Get(),
                Scope = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
