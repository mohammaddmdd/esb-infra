using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Models;


namespace Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; set; }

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
                    InputTest.Set(new []{ RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                SayadId = RandomGenerator.StringMaker.Get(16),
                ShahabId = RandomGenerator.StringMaker.Get(16),
                IdCode = RandomGenerator.StringMaker.Get(),
                IdType = RandomGenerator.IntegerMaker.Get()
            };
        }
    }
}
