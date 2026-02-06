using Test.Unit.Infrastructure;
using Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel;

        static BaseRequestModelBuilder()
        {
            ValidModel = ValidModelBuilder();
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

        private static InputRequestTest ValidModelBuilder()
        {
            return new InputRequestTest()
            {
                NationalCode = RandomGenerator.StringMaker.Get(),
                Name = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
