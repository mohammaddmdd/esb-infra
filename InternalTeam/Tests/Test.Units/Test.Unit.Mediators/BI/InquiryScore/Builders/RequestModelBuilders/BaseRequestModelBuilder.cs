using Test.Unit.Infrastructure;
using Test.Unit.Mediators.BI.InquiryScore.Models;
using Test.Unit.Mediators.BI.InquiryScore.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.BI.InquiryScore.Builders.RequestModelBuilders
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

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

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                BaseAmount = RandomGenerator.LongMaker.Get(),
                BlockAmount = RandomGenerator.LongMaker.Get(),
                CustomerNumber = RandomGenerator.LongMaker.Get(),
                DepositNumber = RandomGenerator.StringMaker.Get(),
                InstallmentAmount = RandomGenerator.LongMaker.Get(),
                PlanCode = RandomGenerator.LongMaker.Get(),
                ReturnTerm = RandomGenerator.LongMaker.Get(),
                ReturnType = RandomGenerator.LongMaker.Get(),
                FromDate = RandomGenerator.StringMaker.GetPerisanDateTime(ConstVariables.PersianDateFormat),
                ToDate = RandomGenerator.StringMaker.GetPerisanDateTime(ConstVariables.PersianDateFormat)
            };
        }
    }
}