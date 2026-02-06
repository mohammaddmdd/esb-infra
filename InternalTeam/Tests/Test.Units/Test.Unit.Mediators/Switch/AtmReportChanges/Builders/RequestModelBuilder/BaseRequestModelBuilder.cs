using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Switch.AtmReportChanges.Models;
using Test.Unit.Mediators.Switch.AtmReportChanges.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Switch.AtmReportChanges.Builders.RequestModelBuilder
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
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTestModel BuildValidModel()
        {
            return new InputRequestTestModel
            {
                FromDate = RandomGenerator.StringMaker.GetPerisanDateTimeNow(Consts.PersianDateFormat),
                ToDate = RandomGenerator.StringMaker.GetPerisanDateTimeNow(Consts.PersianDateFormat)
            };
        }
    }
}
