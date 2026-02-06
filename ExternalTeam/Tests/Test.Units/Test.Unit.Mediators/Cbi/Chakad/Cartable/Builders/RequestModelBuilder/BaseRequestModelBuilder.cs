using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.Cartable.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.Cartable.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static InputRequestTest ValidModel { get; }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                ShahabId = RandomGenerator.StringMaker.Get(16),
                IdCode = RandomGenerator.StringMaker.Get(),
                IdType = RandomGenerator.IntegerMaker.Get(),
                RequestDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss")
            };
        }        
    }
}
