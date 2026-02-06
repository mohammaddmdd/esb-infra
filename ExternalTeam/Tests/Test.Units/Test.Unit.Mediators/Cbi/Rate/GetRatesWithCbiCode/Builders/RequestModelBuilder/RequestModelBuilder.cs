using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
namespace Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Builders.RequestModelBuilder
{
    public class RequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static RequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessTheory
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
            return new InputRequestTest
            {
                Date = RandomGenerator.StringMaker.GetDateTimeNow("yyyyMMdd"),
                PersianDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                PayType = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
